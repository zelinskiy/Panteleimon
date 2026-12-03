using CSharpFunctionalExtensions;
using Microsoft.EntityFrameworkCore;
using Panteleimon.Domain;
using Panteleimon.Domain.Attributes;
using Panteleimon.Domain.Errors;
using System.Collections.Concurrent;
using System.Linq.Expressions;
using System.Reflection;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Panteleimon.Application.Persistence;

public abstract class DbService(AppDbContext db)
{
    private sealed record Box<T>(T Value);

    private static readonly ConcurrentDictionary<Type, PropertyInfo[]> UniqueProps = new();

    protected AppDbContext Db { get; } = db;

    protected async Task<Result<TEntity, Errors<TReq>>> AddAsync<TEntity, TReq>(
        TEntity entity, CancellationToken ct)
        where TEntity : class
    {
        Db.Set<TEntity>().Add(entity);

        try
        {
            await Db.SaveChangesAsync(ct);
        }
        catch (DbUpdateException)
        {
            Db.Entry(entity).State = EntityState.Detached;

            var recheck = await EnsureFreeAsync<TEntity, TReq>(entity, ct);
            if (recheck.IsFailure) return recheck;

            throw;
        }

        return Result.Success<TEntity, Errors<TReq>>(entity);
    }

    // One round trip: SELECT <i> FROM t WHERE prop_i = @v_i UNION ALL ...; each row names a violated property.
    private async Task<Result<TEntity, Errors<TReq>>> EnsureFreeAsync<TEntity, TReq>(
        TEntity entity, CancellationToken ct)
        where TEntity : class
    {
        PropertyInfo[] props =
        [
            .. UniqueProps
                .GetOrAdd(typeof(TEntity), t =>
                    [.. t.GetProperties().Where(p => p.IsDefined(typeof(UniqueAttribute)))])
                .Where(p => p.GetValue(entity) is not null)
        ];

        if (props.Length == 0)
            return Result.Success<TEntity, Errors<TReq>>(entity);

        var violated = await props
            .Select((p, i) => Db.Set<TEntity>().Where(SameValue(p, entity)).Select(_ => i))
            .Aggregate((a, b) => a.Concat(b))
            .ToListAsync(ct);

        var errors = violated.Aggregate(Errors<TReq>.None, (acc, i) => acc.Add(
            PathOf<TReq>(props[i]),
            Failures.AlreadyExists("A record with this value already exists.")));

        return errors.IsEmpty
            ? Result.Success<TEntity, Errors<TReq>>(entity)
            : errors.Fail<TEntity>();
    }

    // e => e.Prop == box.Value ; going through a box makes EF parameterize the value instead of inlining it.
    private static Expression<Func<TEntity, bool>> SameValue<TEntity>(PropertyInfo p, TEntity entity)
    {
        var row = Expression.Parameter(typeof(TEntity), "e");
        var box = Activator.CreateInstance(typeof(Box<>).MakeGenericType(p.PropertyType), p.GetValue(entity))!;
        var value = Expression.Property(Expression.Constant(box), "Value");

        return Expression.Lambda<Func<TEntity, bool>>(Expression.Equal(Expression.Property(row, p), value), row);
    }

    // Entity property name == request property name, by convention (see caveat 1).
    private static ErrorPath<TReq, object> PathOf<TReq>(PropertyInfo entityProp)
    {
        var requestProp = typeof(TReq).GetProperty(entityProp.Name)
            ?? throw new InvalidOperationException(
                $"[Unique] {entityProp.DeclaringType!.Name}.{entityProp.Name} has no matching property on {typeof(TReq).Name}.");

        var wireName = requestProp.GetCustomAttribute<JsonPropertyNameAttribute>()?.Name
            ?? JsonNamingPolicy.CamelCase.ConvertName(requestProp.Name);

        return ErrorPath.Of<TReq>().Member<object>(wireName);
    }
}
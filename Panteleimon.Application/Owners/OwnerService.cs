using CSharpFunctionalExtensions;
using Microsoft.EntityFrameworkCore;
using Panteleimon.Application.Persistence;
using Panteleimon.Contracts.Owners;   // brings the generated Name() extension into scope
using Panteleimon.Domain.Errors;
using Panteleimon.Domain.Owners;

namespace Panteleimon.Application.Owners;

using CreateResult = Result<Owner, Errors<CreateOwnerRequest>>;

public sealed class OwnerService(AppDbContext db)
{
    public async Task<Result<OwnerId, Errors<CreateOwnerRequest>>> CreateAsync(
    CreateOwnerRequest request, CancellationToken ct = default)
    {
        var name = ErrorPath.Of<CreateOwnerRequest>().Name();

        var created = Owner.Create(request.Name).Under(name);
        if (created.IsFailure)
            return Result.Failure<OwnerId, Errors<CreateOwnerRequest>>(created.Error);

        var free = await EnsureNameIsFreeAsync(created.Value, name, ct);
        if (free.IsFailure)
            return Result.Failure<OwnerId, Errors<CreateOwnerRequest>>(free.Error);

        var saved = await SaveAsync(free.Value, name, ct);

        return saved.Map(owner => owner.Id);   // synchronous Map on Result<T, E>

        //return Owner.Create(request.Name)
        //    .Under(name)
        //    .BindAsync(owner => EnsureNameIsFreeAsync(owner, name, ct))
        //    .BindAsync(owner => SaveAsync(owner, name, ct))
        //    .Map(owner => owner.Id);
    }

    public async Task<Result<OwnerResponse, Errors<OwnerId>>> GetAsync(
        OwnerId id, CancellationToken ct = default)
    {
        var owner = await db.Owners
            .Where(o => o.Id == id)
            .Select(o => new OwnerResponse(o.Id, o.Name))
            .FirstOrDefaultAsync(ct);

        return owner is null
            ? Errors<OwnerId>.Of(OwnerErrors.NotFound).Fail<OwnerResponse>()
            : Result.Success<OwnerResponse, Errors<OwnerId>>(owner);
    }

    private async Task<CreateResult> EnsureNameIsFreeAsync(
        Owner owner, ErrorPath<CreateOwnerRequest, string> name, CancellationToken ct) =>
        await db.Owners.AnyAsync(o => o.Name == owner.Name, ct)
            ? NameTaken(name)
            : Result.Success<Owner, Errors<CreateOwnerRequest>>(owner);

    private async Task<CreateResult> SaveAsync(
        Owner owner, ErrorPath<CreateOwnerRequest, string> name, CancellationToken ct)
    {
        db.Owners.Add(owner);

        try
        {
            await db.SaveChangesAsync(ct);
        }
        catch (DbUpdateException)
        {
            // Provider-neutral race handling: if the row now exists, the unique index rejected us.
            db.ChangeTracker.Clear();

            if (await db.Owners.AnyAsync(o => o.Name == owner.Name, ct))
                return NameTaken(name);

            throw;
        }

        return Result.Success<Owner, Errors<CreateOwnerRequest>>(owner);
    }

    private static CreateResult NameTaken(ErrorPath<CreateOwnerRequest, string> name) =>
        Errors<CreateOwnerRequest>.None.Add(name, OwnerErrors.NameTaken).Fail<Owner>();
}
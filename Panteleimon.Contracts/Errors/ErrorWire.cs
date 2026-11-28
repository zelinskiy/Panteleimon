using System.Collections.Concurrent;
using System.Reflection;
using System.Text.Json;
using Panteleimon.Domain.Errors;

namespace Panteleimon.Contracts.Errors;

/// <summary>Typed ErrorKind chain -> dotted type path + flat context. Convention-based, cached per type.</summary>
internal static class ErrorWire
{
    private sealed record Shape(string Segment, PropertyInfo? Inner, PropertyInfo[] Context);

    private static readonly ConcurrentDictionary<Type, Shape> Shapes = new();

    public static (string Type, Dictionary<string, object?>? Context) Describe(ErrorKind kind)
    {
        var segments = new List<string>();
        object current = kind;

        while (true)
        {
            var shape = Shapes.GetOrAdd(current.GetType(), Analyze);
            segments.Add(shape.Segment);

            if (shape.Inner is not null)
            {
                current = shape.Inner.GetValue(current)!;
                continue;
            }

            var leaf = current;
            var context = shape.Context.Length == 0
                ? null
                : shape.Context.ToDictionary(
                    p => JsonNamingPolicy.CamelCase.ConvertName(p.Name),
                    p => p.GetValue(leaf));

            return (string.Join('.', segments), context);
        }
    }

    private static Shape Analyze(Type type)
    {
        var props = type.GetProperties(
            BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly);
        var inner = props.SingleOrDefault(p => p.Name == "Inner");

        if (inner is not null && props.Length > 1)
            throw new InvalidOperationException(
                $"{type.Name}: a kind that wraps an Inner kind must not carry its own context.");

        return new Shape(SnakeCase(type.Name), inner, inner is null ? props : []);
    }

    private static string SnakeCase(string name) =>
        string.Concat(name.Select((c, i) =>
            char.IsUpper(c) ? (i > 0 ? "_" : "") + char.ToLowerInvariant(c) : c.ToString()));
}
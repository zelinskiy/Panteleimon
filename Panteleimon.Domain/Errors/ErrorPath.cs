using System.Collections.Immutable;
using System.ComponentModel;
using System.Globalization;

namespace Panteleimon.Domain.Errors;

/// <summary>
/// A route from request type TRoot down to a node of type TNode, in wire names ("lines.2.quantity").
/// Obtain one from <see cref="ErrorPath.Of{T}"/> and the generated per-property extensions.
/// </summary>
public readonly struct ErrorPath<TRoot, TNode>
{
    private readonly ImmutableArray<string> _segments;

    internal ErrorPath(ImmutableArray<string> segments) => _segments = segments;

    /// <summary>Reading is harmless; only construction is restricted.</summary>
    public ImmutableArray<string> Segments =>
        _segments.IsDefault ? ImmutableArray<string>.Empty : _segments;

    /// <summary>For generated code only. This is the one string-taking door into the typed world.</summary>
    [EditorBrowsable(EditorBrowsableState.Never)]
    public ErrorPath<TRoot, TNext> Member<TNext>(string wireName) =>
        new(Segments.Add(wireName));

    public override string ToString() => string.Join('.', Segments);
}

public static class ErrorPath
{
    /// <summary>The root path: errors about the whole of T.</summary>
    public static ErrorPath<T, T> Of<T>() => new(ImmutableArray<string>.Empty);

    /// <summary>Index into a collection property; the generator normalizes collections to IReadOnlyList.</summary>
    public static ErrorPath<TRoot, TItem> Item<TRoot, TItem>(
        this ErrorPath<TRoot, IReadOnlyList<TItem>> path, int index) =>
        path.Member<TItem>(index.ToString(CultureInfo.InvariantCulture));
}

/// <summary>Marks a request type for generation of its typed error paths.</summary>
[AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct)]
public sealed class ErrorShapeAttribute : Attribute;
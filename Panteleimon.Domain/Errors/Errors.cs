using System.Collections.Immutable;
using CSharpFunctionalExtensions;

namespace Panteleimon.Domain.Errors;

public sealed record Failure(ErrorKind Kind, string Message);

/// <summary>Untyped immutable tree. Public and read-only so Contracts can serialize it.</summary>
public sealed class ErrorNode
{
    internal static readonly ErrorNode Empty =
        new(ImmutableList<Failure>.Empty, ImmutableSortedDictionary<string, ErrorNode>.Empty);

    public static ErrorNode Root => Empty;

    private ErrorNode(ImmutableList<Failure> own, ImmutableSortedDictionary<string, ErrorNode> children)
    {
        Own = own;
        Children = children;
    }

    public ImmutableList<Failure> Own { get; }
    public ImmutableSortedDictionary<string, ErrorNode> Children { get; }
    public bool IsEmpty => Own.IsEmpty && Children.IsEmpty;

    internal ErrorNode Add(ImmutableArray<string> path, Failure failure, int depth = 0)
    {
        if (depth == path.Length)
            return new(Own.Add(failure), Children);

        var key = path[depth];
        var child = Children.GetValueOrDefault(key) ?? Empty;
        return new(Own, Children.SetItem(key, child.Add(path, failure, depth + 1)));
    }

    internal ErrorNode Prefix(ImmutableArray<string> path)
    {
        if (IsEmpty) return Empty;

        var node = this;
        for (var i = path.Length - 1; i >= 0; i--)
            node = new(ImmutableList<Failure>.Empty, Empty.Children.Add(path[i], node));
        return node;
    }

    internal ErrorNode Merge(ErrorNode other)
    {
        var children = other.Children.Aggregate(Children, (acc, kv) =>
            acc.SetItem(kv.Key, acc.TryGetValue(kv.Key, out var mine) ? mine.Merge(kv.Value) : kv.Value));

        return new(Own.AddRange(other.Own), children);
    }

    internal ImmutableList<Failure> Find(ImmutableArray<string> path)
    {
        var node = this;
        foreach (var segment in path)
        {
            if (!node.Children.TryGetValue(segment, out var next))
                return ImmutableList<Failure>.Empty;
            node = next;
        }
        return node.Own;
    }

    public IEnumerable<Failure> AllFailures() =>
        Own.Concat(Children.Values.SelectMany(c => c.AllFailures()));

    /// <summary>The one string-path door. Only for framework-originated errors (ModelState).</summary>
    public ErrorNode AddUntyped(IEnumerable<string> path, Failure failure) =>
        Add([.. path], failure);
}

/// <summary>Sparse tree of failures, shaped like T. T is a phantom: it exists only to constrain paths.</summary>
public readonly struct Errors<T>
{
    private readonly ErrorNode? _node;
    internal Errors(ErrorNode node) => _node = node;

    public ErrorNode Tree => _node ?? ErrorNode.Empty;
    public bool IsEmpty => Tree.IsEmpty;

    public static Errors<T> None => default;
    public static Errors<T> Of(Failure failure) => new(ErrorNode.Empty.Add([], failure)); // "the whole T is wrong"

    public Errors<T> Add<TNode>(ErrorPath<T, TNode> at, Failure failure) =>
        new(Tree.Add(at.Segments, failure));

    // TODO: find out if this could be hacked at all
    // NB: TNode is generally deducible from teh context
    //public static Errors<T> operator +(Errors<T> errors, (ErrorPath<T, object> At, Failure Failure) item) =>
    //    errors.Add(item.At, item.Failure);

    /// <summary>Accumulate: same shape, union of both trees.</summary>
    public Errors<T> Merge(Errors<T> other) => new(Tree.Merge(other.Tree));

    // TODO: find out if this could be hacked at all
    //public static Errors<T> operator |(Errors<T> errors, (ErrorPath<T, object> At, Failure Failure) item) =>
    //    errors.Add(item.At, item.Failure);

    /// <summary>Lift: errors relative to T become errors relative to TParent, nested under `at`.</summary>
    public Errors<TParent> Under<TParent>(ErrorPath<TParent, T> at) => new(Tree.Prefix(at.Segments));

    /// <summary>Collapse: shapes don't align, so every failure is rewritten and placed at one parent node.</summary>
    public Errors<TParent> CollapseTo<TParent, TNode>(
        ErrorPath<TParent, TNode> at, Func<Failure, Failure> map) =>
        new(Tree.AllFailures().Aggregate(ErrorNode.Empty, (n, f) => n.Add(at.Segments, map(f))));

    /// <summary>Typed read: also what Blazor uses to show a field's messages.</summary>
    public ImmutableList<Failure> At<TNode>(ErrorPath<T, TNode> at) => Tree.Find(at.Segments);

    public Result<TRes, Errors<T>> Fail<TRes>() =>
        IsEmpty
            ? throw new InvalidOperationException("A failure needs at least one error.")
            : Result.Failure<TRes, Errors<T>>(this);
}

//public sealed class ApiFailureException(ErrorNode tree) : Exception("Request failed with expected errors.")
//{
//    public ErrorNode Tree { get; } = tree;
//}
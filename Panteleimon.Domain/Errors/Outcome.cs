// Panteleimon.Domain/Errors/Outcome.cs
namespace Panteleimon.Domain.Errors;

/// <summary>Success TRes, or failure Errors shaped like TReq. A class, so there is no invalid default(struct) state.</summary>
public sealed class Outcome<TReq, TRes>
{
    private readonly TRes? _value;
    private readonly Errors<TReq> _problems;

    private Outcome(TRes value) { _value = value; IsSuccess = true; }
    private Outcome(Errors<TReq> problems)
    {
        if (problems.IsEmpty)
            throw new ArgumentException("A failure needs at least one error.", nameof(problems));
        _problems = problems;
    }

    public bool IsSuccess { get; }
    public TRes Value => IsSuccess ? _value! : throw new InvalidOperationException("Outcome is a failure.");
    public Errors<TReq> Problems => !IsSuccess ? _problems : throw new InvalidOperationException("Outcome is a success.");

    public static implicit operator Outcome<TReq, TRes>(TRes value) => new(value);
    public static implicit operator Outcome<TReq, TRes>(Errors<TReq> problems) => new(problems);

    // dependent steps: short-circuit
    public Outcome<TReq, TNext> Bind<TNext>(Func<TRes, Outcome<TReq, TNext>> next) =>
        IsSuccess ? next(_value!) : _problems;

    public Outcome<TReq, TNext> Map<TNext>(Func<TRes, TNext> f) =>
        IsSuccess ? f(_value!) : _problems;

    // re-root into the caller's request type
    public Outcome<TParent, TRes> Under<TParent>(ErrorPath<TParent, TReq> at) =>
        IsSuccess ? _value! : _problems.Under(at);

    public T Match<T>(Func<TRes, T> ok, Func<Errors<TReq>, T> fail) =>
        IsSuccess ? ok(_value!) : fail(_problems);

    /// <summary>For code that prefers the original "throw the Left" style at the boundary.</summary>
    public TRes Unwrap() =>
        IsSuccess ? _value! : throw new ApiFailureException(_problems.Tree);
}

public sealed class ApiFailureException(ErrorNode tree) : Exception("Request failed with expected errors.")
{
    public ErrorNode Tree { get; } = tree;
}

public static class Outcome
{
    // independent checks: both run, errors accumulate
    public static Outcome<TReq, (A, B)> Zip<TReq, A, B>(Outcome<TReq, A> a, Outcome<TReq, B> b) =>
        (a.IsSuccess, b.IsSuccess) switch
        {
            (true, true) => (a.Value, b.Value),
            (false, false) => a.Problems.Merge(b.Problems),
            (false, true) => a.Problems,
            _ => b.Problems
        };

    // async chaining (EitherT-over-Task by hand); the other operators follow the same three lines
    public static async Task<Outcome<TReq, TNext>> BindAsync<TReq, TRes, TNext>(
        this Task<Outcome<TReq, TRes>> source, Func<TRes, Task<Outcome<TReq, TNext>>> next)
    {
        var outcome = await source;
        return outcome.IsSuccess ? await next(outcome.Value) : outcome.Problems;
    }

    public static Task<Outcome<TReq, TNext>> BindAsync<TReq, TRes, TNext>(
        this Outcome<TReq, TRes> source, Func<TRes, Task<Outcome<TReq, TNext>>> next) =>
        source.IsSuccess
            ? next(source.Value)
            : Task.FromResult<Outcome<TReq, TNext>>(source.Problems);

    public static async Task<Outcome<TReq, TNext>> Map<TReq, TRes, TNext>(
        this Task<Outcome<TReq, TRes>> source, Func<TRes, TNext> f) =>
        (await source).Map(f);

    public static async Task<Outcome<TParent, TRes>> Under<TParent, TReq, TRes>(
        this Task<Outcome<TReq, TRes>> source, ErrorPath<TParent, TReq> at) =>
        (await source).Under(at);

    // LINQ query syntax: `from a in ... from b in ...` without nested ifs
    public static async Task<Outcome<TReq, TC>> SelectMany<TReq, TA, TB, TC>(
        this Task<Outcome<TReq, TA>> source,
        Func<TA, Task<Outcome<TReq, TB>>> bind,
        Func<TA, TB, TC> project)
    {
        var a = await source;
        if (!a.IsSuccess) return a.Problems;

        var b = await bind(a.Value);
        return b.IsSuccess ? project(a.Value, b.Value) : b.Problems;
    }
}
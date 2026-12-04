using CSharpFunctionalExtensions;

namespace Panteleimon.Domain.Errors;

public static class ErrorResults
{
    public static Result<TRes, Errors<TParent>> Under<TRes, TReq, TParent>(
        this Result<TRes, Errors<TReq>> result, ErrorPath<TParent, TReq> at) =>
        result.IsSuccess
            ? Result.Success<TRes, Errors<TParent>>(result.Value)
            : Result.Failure<TRes, Errors<TParent>>(result.Error.Under(at));

    // A domain failure becomes an error on the given node.
    public static Result<TRes, Errors<TReq>> Under<TRes, TReq, TNode>(
        this Result<TRes, Failure> result, ErrorPath<TReq, TNode> at) =>
        result.IsSuccess
            ? Result.Success<TRes, Errors<TReq>>(result.Value)
            : Result.Failure<TRes, Errors<TReq>>(Errors<TReq>.None.Add(at, result.Error));

    public static UnitResult<Errors<TReq>> Under<TReq, TNode>(
        this UnitResult<Failure> result, ErrorPath<TReq, TNode> at) =>
        result.IsSuccess
            ? UnitResult.Success<Errors<TReq>>()
            : UnitResult.Failure(Errors<TReq>.None.Add(at, result.Error));

    public static async Task<Result<TRes, Errors<TParent>>> Under<TRes, TReq, TParent>(
        this Task<Result<TRes, Errors<TReq>>> task, ErrorPath<TParent, TReq> at) =>
        (await task).Under(at);

    // Same lifting for the failure-only result.
    public static UnitResult<Errors<TParent>> Under<TReq, TParent>(
        this UnitResult<Errors<TReq>> result, ErrorPath<TParent, TReq> at) =>
        result.IsSuccess
            ? UnitResult.Success<Errors<TParent>>()
            : UnitResult.Failure<Errors<TParent>>(result.Error.Under(at));

    // independent checks: both run, errors accumulate
    public static Result<(A, B), Errors<TReq>> Zip<TReq, A, B>(
        Result<A, Errors<TReq>> a, Result<B, Errors<TReq>> b) =>
        (a.IsSuccess, b.IsSuccess) switch
        {
            (true, true) => Result.Success<(A, B), Errors<TReq>>((a.Value, b.Value)),
            (false, false) => Result.Failure<(A, B), Errors<TReq>>(a.Error.Merge(b.Error)),
            (false, true) => Result.Failure<(A, B), Errors<TReq>>(a.Error),
            _ => Result.Failure<(A, B), Errors<TReq>>(b.Error)
        };

    // "throw the Left" style, for deep code; the exception handler turns it into the response
    public static TRes Unwrap<TRes, TReq>(this Result<TRes, Errors<TReq>> result) =>
        result.IsSuccess ? result.Value : throw new ApiFailureException(result.Error.Tree);
}
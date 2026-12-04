using CSharpFunctionalExtensions;
using Microsoft.AspNetCore.Mvc;
using Panteleimon.Domain.Errors;

namespace Panteleimon.Api.Http;

internal static class ResultExtensions
{
    public static IActionResult ToActionResult<TRes, TReq>(
        this Result<TRes, Errors<TReq>> result, Func<TRes, IActionResult> ok) =>
        result.IsSuccess ? ok(result.Value) : ApiProblemFactory.ToResult(result.Error.Tree);

    public static IActionResult ToActionResult<TReq>(
        this UnitResult<Errors<TReq>> result, Func<IActionResult> ok) =>
        result.IsSuccess ? ok() : ApiProblemFactory.ToResult(result.Error.Tree);
}
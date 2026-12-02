using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Panteleimon.Contracts.Errors;
using Panteleimon.Domain.Errors;

namespace Panteleimon.Api.Http;

internal static class ApiProblemFactory
{
    // Min() doubles as precedence: validation 400 < not found 404 < conflict 409. Deterministic.
    public static int StatusOf(ErrorNode tree) => tree.AllFailures().Min(f => f.Kind switch
    {
        ErrorKind.Validation => StatusCodes.Status400BadRequest,
        ErrorKind.NotFound => StatusCodes.Status404NotFound,
        ErrorKind.Conflict => StatusCodes.Status409Conflict,
        _ => StatusCodes.Status500InternalServerError
    });

    public static ObjectResult ToResult(ErrorNode tree) =>
        new(ErrorTree.From(tree)) { StatusCode = StatusOf(tree) };

    // DataAnnotations: the one place strings enter. Paths come from the framework, not from our code.
    public static ObjectResult FromModelState(ModelStateDictionary modelState)
    {
        var tree = modelState
            .Where(e => e.Value is { Errors.Count: > 0 })
            .SelectMany(e => e.Value!.Errors.Select(err => (e.Key, err.ErrorMessage)))
            .Aggregate(
                ErrorNode.Root,
                (node, x) => node.AddUntyped(Segments(x.Key), Invalid(x.ErrorMessage)));

        return ToResult(tree);
    }

    private static Failure Invalid(string message) =>
        new(new ErrorKind.Validation(new ValidationKind.Invalid()), message);

    // "Address.Street", "Items[2].Name" and "$.Name" all become wire-name segments.
    private static IEnumerable<string> Segments(string key) =>
        key.Split(['.', '[', ']'], StringSplitOptions.RemoveEmptyEntries)
           .Where(s => s != ErrorTree.SelfKey)
           .Select(JsonNamingPolicy.CamelCase.ConvertName);
}
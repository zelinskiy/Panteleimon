using Microsoft.AspNetCore.Diagnostics;
using Panteleimon.Contracts.Errors;
using Panteleimon.Domain.Errors;

namespace Panteleimon.Api.Http;

internal sealed class ApiFailureHandler : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext http, Exception exception, CancellationToken ct)
    {
        if (exception is not ApiFailureException failure)
            return false;   // unexpected: falls through to the default ProblemDetails response and logging

        http.Response.StatusCode = ApiProblemFactory.StatusOf(failure.Tree);
        await http.Response.WriteAsJsonAsync(ErrorTree.From(failure.Tree), ct);
        return true;
    }
}
using Microsoft.AspNetCore.Mvc;
using Panteleimon.Api.Http;
using Panteleimon.Application.Docks;
using Panteleimon.Contracts.Errors;
using Panteleimon.Contracts.Docks;
using Panteleimon.Domain.Docks;

namespace Panteleimon.Api.Controllers;

[ApiController]
[Route("api/docks")]
public sealed class DocksController(DockService docks) : ControllerBase
{
    [HttpPost]
    [ProducesResponseType<CreateDockResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType<ErrorTree>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ErrorTree>(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Create(CreateDockRequest request, CancellationToken ct)
    {
        var result = await docks.CreateAsync(request, ct);
        Func<DockId, IActionResult> callback = (id) => CreatedAtAction(
            nameof(GetById),
            new { id = id.Value },
            new CreateDockResponse(id)
        );
        return result.ToActionResult(callback);
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType<DockResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ErrorTree>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(Guid id, CancellationToken ct)
    {
        var result = await docks.GetAsync(DockId.From(id), ct);
        return result.ToActionResult(Ok);
    }
}

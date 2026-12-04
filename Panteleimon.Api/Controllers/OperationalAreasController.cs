using Microsoft.AspNetCore.Mvc;

using Panteleimon.Api.Http;
using Panteleimon.Application.Areas;
using Panteleimon.Contracts.Areas;
using Panteleimon.Contracts.Errors;
using Panteleimon.Domain.Areas;

namespace Panteleimon.Api.Controllers;

[ApiController]
[Route("api/areas")]
public sealed class OperationalAreasController(OperationalAreaService areas) : ControllerBase
{
    [HttpPost]
    [ProducesResponseType<CreateOperationalAreaResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType<ErrorTree>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ErrorTree>(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Create(CreateOperationalAreaRequest request, CancellationToken ct)
    {
        var result = await areas.CreateAsync(request, ct);
        Func<OperationalAreaId, IActionResult> callback = (id) => CreatedAtAction(
            nameof(GetById),
            new { id = id.Value },
            new CreateOperationalAreaResponse(id)
        );
        return result.ToActionResult(callback);
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType<OperationalAreaResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ErrorTree>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(Guid id, CancellationToken ct)
    {
        var result = await areas.GetAsync(OperationalAreaId.From(id), ct);
        return result.ToActionResult(Ok);
    }

    [HttpPut("{id:guid}/boundary")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ErrorTree>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ErrorTree>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Redraw(Guid id, RedrawOperationalAreaRequest request, CancellationToken ct)
    {
        var result = await areas.RedrawAsync(OperationalAreaId.From(id), request, ct);
        return result.ToActionResult(() => NoContent());
    }
}

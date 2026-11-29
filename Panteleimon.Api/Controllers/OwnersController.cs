using Microsoft.AspNetCore.Mvc;
using Panteleimon.Api.Http;
using Panteleimon.Application.Owners;
using Panteleimon.Contracts.Errors;
using Panteleimon.Contracts.Owners;
using Panteleimon.Domain.Owners;

namespace Panteleimon.Api.Controllers;

[ApiController]
[Route("api/owners")]
public sealed class OwnersController(OwnerService ownerService) : ControllerBase
{
    [HttpPost]
    [ProducesResponseType<CreateOwnerResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType<ErrorTree>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ErrorTree>(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Create(CreateOwnerRequest request, CancellationToken ct)
    {
        var result = await ownerService.CreateAsync(request, ct);
        Func<OwnerId, IActionResult> callback = (id) => CreatedAtAction(
            nameof(GetById), 
            new { id = id.Value }, 
            new CreateOwnerResponse(id)
        );
        return result.ToActionResult(callback);
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType<OwnerResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ErrorTree>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(Guid id, CancellationToken ct) {
        var result = await ownerService.GetAsync(OwnerId.From(id), ct);
        return result.ToActionResult(Ok);
    }
}
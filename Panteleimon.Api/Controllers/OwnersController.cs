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
    public async Task<IActionResult> Create(CreateOwnerRequest request, CancellationToken ct) =>
        (await ownerService.CreateAsync(request, ct)).ToActionResult(id =>
            CreatedAtAction(nameof(GetById), new { id = id.Value }, new CreateOwnerResponse(id)));

    [HttpGet("{id:guid}")]
    [ProducesResponseType<OwnerResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ErrorTree>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(Guid id, CancellationToken ct) =>
        (await ownerService.GetAsync(OwnerId.From(id), ct)).ToActionResult(owner => Ok(owner));
}
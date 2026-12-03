using Microsoft.AspNetCore.Mvc;
using Panteleimon.Api.Http;
using Panteleimon.Application.Pharmacies;
using Panteleimon.Contracts.Errors;
using Panteleimon.Contracts.Pharmacies;
using Panteleimon.Domain.Pharmacies;

namespace Panteleimon.Api.Controllers;

[ApiController]
[Route("api/pharmacies")]
public sealed class PharmaciesController(PharmacyService pharmacies) : ControllerBase
{
    [HttpPost]
    [ProducesResponseType<CreatePharmacyResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType<ErrorTree>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ErrorTree>(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Create(CreatePharmacyRequest request, CancellationToken ct)
    {
        var result = await pharmacies.CreateAsync(request, ct);
        Func<PharmacyId, IActionResult> callback = (id) => CreatedAtAction(
            nameof(GetById),
            new { id = id.Value },
            new CreatePharmacyResponse(id)
        );
        return result.ToActionResult(callback);
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType<PharmacyResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ErrorTree>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(Guid id, CancellationToken ct)
    {
        var result = await pharmacies.GetAsync(PharmacyId.From(id), ct);
        return result.ToActionResult(Ok);
    }
}

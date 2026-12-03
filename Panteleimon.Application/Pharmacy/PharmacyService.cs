using CSharpFunctionalExtensions;
using Microsoft.EntityFrameworkCore;
using Panteleimon.Application.Persistence;
using Panteleimon.Contracts.Pharmacies;
using Panteleimon.Domain.Errors;
using Panteleimon.Domain.Owners;
using Panteleimon.Domain.Pharmacies;

namespace Panteleimon.Application.Pharmacies;

public sealed class PharmacyService(AppDbContext db) : DbService(db)
{
    public async Task<Result<PharmacyId, Errors<CreatePharmacyRequest>>> CreateAsync(
        CreatePharmacyRequest request, CancellationToken ct = default)
    {
        var path = ErrorPath.Of<CreatePharmacyRequest>();
        var errors = Errors<CreatePharmacyRequest>.None;

        if (request.OwnerId is not { } ownerId || !await Db.Owners.AnyAsync(o => o.Id == ownerId, ct))
            errors = errors.Add(path.OwnerId(), OwnerErrors.NotFound);

        if (Pharmacy.CheckName(request.Name) is { } nameFailure)
            errors = errors.Add(path.Name(), nameFailure);

        if (Pharmacy.CheckLatitude(request.Latitude) is { } latitudeFailure)
            errors = errors.Add(path.Latitude(), latitudeFailure);

        if (Pharmacy.CheckLongitude(request.Longitude) is { } longitudeFailure)
            errors = errors.Add(path.Longitude(), longitudeFailure );

        if (!errors.IsEmpty)
            return errors.Fail<PharmacyId>();

        var pharmacy = Pharmacy.Create(request);

        return await AddAsync<Pharmacy, CreatePharmacyRequest>(pharmacy, ct)
            .Map(p => p.Id);
    }

    public async Task<Result<PharmacyResponse, Errors<PharmacyId>>> GetAsync(
        PharmacyId id, CancellationToken ct = default)
    {
        var pharmacy = await Db.Pharmacies
            .Where(p => p.Id == id)
            .Select(p => PharmacyResponse.From(p))
            .FirstOrDefaultAsync(ct);

        return pharmacy is null
            ? Errors<PharmacyId>.Of(PharmacyErrors.NotFound).Fail<PharmacyResponse>()
            : Result.Success<PharmacyResponse, Errors<PharmacyId>>(pharmacy);
    }
}

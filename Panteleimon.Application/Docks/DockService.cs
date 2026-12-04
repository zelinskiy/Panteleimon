using CSharpFunctionalExtensions;
using Microsoft.EntityFrameworkCore;
using Panteleimon.Application.Persistence;
using Panteleimon.Contracts.Docks;
using Panteleimon.Domain.Docks;
using Panteleimon.Domain.Errors;
using Panteleimon.Domain.Pharmacies;

namespace Panteleimon.Application.Docks;

public sealed class DockService(AppDbContext db) : DbService(db)
{
    public async Task<Result<DockId, Errors<CreateDockRequest>>> CreateAsync(
        CreateDockRequest request, CancellationToken ct = default)
    {
        var path = ErrorPath.Of<CreateDockRequest>();
        var errors = Errors<CreateDockRequest>.None;

        if (Dock.CheckName(request.Name) is { } nameFailure)
            errors = errors.Add(path.Name(), nameFailure);

        if (Dock.CheckCapacity(request.Capacity) is { } capacityFailure)
            errors = errors.Add(path.Capacity(), capacityFailure);

        if (request.PharmacyId is { } pharmacyId
            && !await Db.Pharmacies.AnyAsync(p => p.Id == pharmacyId, ct))
            errors = errors.Add(path.PharmacyId(), PharmacyErrors.NotFound);

        if (Dock.CheckLatitude(request.Latitude) is { } latitudeFailure)
            errors = errors.Add(path.Latitude(), latitudeFailure);

        if (Dock.CheckLongitude(request.Longitude) is { } longitudeFailure)
            errors = errors.Add(path.Longitude(), longitudeFailure);

        if (!errors.IsEmpty)
            return errors.Fail<DockId>();

        var dock = Dock.Create(request);

        return await AddAsync<Dock, CreateDockRequest>(dock, ct)
            .Map(d => d.Id);
    }

    public async Task<Result<DockResponse, Errors<DockId>>> GetAsync(
        DockId id, CancellationToken ct = default)
    {
        var dock = await Db.Docks
            .Where(d => d.Id == id)
            .Select(d => DockResponse.From(d))
            .FirstOrDefaultAsync(ct);

        return dock is null
            ? Errors<DockId>.Of(DockErrors.NotFound).Fail<DockResponse>()
            : Result.Success<DockResponse, Errors<DockId>>(dock);
    }
}

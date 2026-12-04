using CSharpFunctionalExtensions;

using Microsoft.EntityFrameworkCore;

using Panteleimon.Application.Persistence;
using Panteleimon.Contracts.Areas;
using Panteleimon.Domain;
using Panteleimon.Domain.Areas;
using Panteleimon.Domain.Errors;

namespace Panteleimon.Application.Areas;

public sealed class OperationalAreaService(AppDbContext db) : DbService(db)
{
    public async Task<Result<OperationalAreaId, Errors<CreateOperationalAreaRequest>>> CreateAsync(
        CreateOperationalAreaRequest request, CancellationToken ct = default)
    {
        var path = ErrorPath.Of<CreateOperationalAreaRequest>();

        return await Check(request.Boundary, path.Boundary())
            .Bind(positions => OperationalArea.Create(positions).Under(path.Boundary()))
            .Bind(area => AddAsync<OperationalArea, CreateOperationalAreaRequest>(area, ct))
            .Map(a => a.Id);
    }

    public async Task<Result<OperationalAreaResponse, Errors<OperationalAreaId>>> GetAsync(
        OperationalAreaId id, CancellationToken ct = default)
    {
        var boundary = await Db.OperationalAreas
            .Where(a => a.Id == id)
            .Select(a => a.Boundary)
            .FirstOrDefaultAsync(ct);

        if (boundary is null)
            return Errors<OperationalAreaId>
                .Of(OperationalAreaErrors.NotFound)
                .Fail<OperationalAreaResponse>();

        // Stored closed ring: drop the repeated last vertex for the wire.
        var points = boundary
            .Take(boundary.Count - 1)
            .Select(p => new GeoPoint(p.Latitude, p.Longitude))
            .ToList();

        return new OperationalAreaResponse(id, points);
    }

    public async Task<UnitResult<Errors<RedrawOperationalAreaRequest>>> RedrawAsync(
        OperationalAreaId id, RedrawOperationalAreaRequest request, CancellationToken ct = default)
    {
        var path = ErrorPath.Of<RedrawOperationalAreaRequest>();

        var area = await Db.OperationalAreas.FirstOrDefaultAsync(a => a.Id == id, ct);

        // The id sits on the route, not in the body: report it at the root of the request tree.
        if (area is null)
            return Errors<RedrawOperationalAreaRequest>.Of(OperationalAreaErrors.NotFound);

        var result = Check(request.Boundary, path.Boundary())
            .Bind(positions => area.Redraw(positions).Under(path.Boundary()));

        if (result.IsSuccess)
            await Db.SaveChangesAsync(ct);

        return result;
    }

    // Coordinate validation only; the domain validates the shape.
    private static Result<IReadOnlyList<GeoPosition>, Errors<TReq>> Check<TReq>(
        IReadOnlyList<GeoPointDto>? points, ErrorPath<TReq, IReadOnlyList<GeoPointDto>> at)
    {
        if (points is null || points.Count == 0)
            return Errors<TReq>.None
                .Add(at, Failures.TooFewElements(OperationalArea.MinVertices))
                .Fail<IReadOnlyList<GeoPosition>>();

        var errors = Errors<TReq>.None;

        for (var i = 0; i < points.Count; i++)
        {
            var item = at.Item(i);

            if (GeoPosition.CheckLatitude(points[i]?.Latitude) is { } latFailure)
                errors = errors.Add(item.Latitude(), latFailure);

            if (GeoPosition.CheckLongitude(points[i]?.Longitude) is { } lonFailure)
                errors = errors.Add(item.Longitude(), lonFailure);
        }

        if (!errors.IsEmpty)
            return errors.Fail<IReadOnlyList<GeoPosition>>();

        return Result.Success<IReadOnlyList<GeoPosition>, Errors<TReq>>(
            [.. points.Select(p => GeoPosition.From(p.Latitude!.Value, p.Longitude!.Value))]);
    }
}
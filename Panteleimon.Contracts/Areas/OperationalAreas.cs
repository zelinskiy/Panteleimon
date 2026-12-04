using System.ComponentModel.DataAnnotations;

using Panteleimon.Domain.Areas;
using Panteleimon.Domain.Errors;

namespace Panteleimon.Contracts.Areas;

// DataAnnotations give Blazor's EditForm validation for free; the server re-checks in OperationalArea.
// [ErrorShape] makes the generator emit CreateOperationalAreaRequestPaths (Boundary<TRoot>() etc.).
[ErrorShape]
public sealed record CreateOperationalAreaRequest
{
    [Required, MinLength(OperationalArea.MinVertices)]
    public IReadOnlyList<GeoPointDto>? Boundary { get; init; }
}

[ErrorShape]
public sealed record RedrawOperationalAreaRequest
{
    [Required, MinLength(OperationalArea.MinVertices)]
    public IReadOnlyList<GeoPointDto>? Boundary { get; init; }
}

[ErrorShape]
public sealed record GeoPointDto
{
    [Required, Range(-90d, 90d)]
    public double? Latitude { get; init; }

    [Required, Range(-180d, 180d)]
    public double? Longitude { get; init; }
}

public sealed record CreateOperationalAreaResponse(OperationalAreaId Id);

public sealed record OperationalAreaResponse(
    OperationalAreaId Id,
    IReadOnlyList<GeoPoint> Boundary);

public sealed record GeoPoint(double Latitude, double Longitude);

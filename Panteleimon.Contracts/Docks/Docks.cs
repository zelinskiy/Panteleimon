using System.ComponentModel.DataAnnotations;
using Panteleimon.Domain.Docks;
using Panteleimon.Domain.Errors;
using Panteleimon.Domain.Pharmacies;

namespace Panteleimon.Contracts.Docks;

[ErrorShape]
public sealed record CreateDockRequest : ICreateDockInput
{
    [Required, StringLength(Dock.NameMaxLength)]
    public string? Name { get; init; }

    [Required, Range(Dock.MinCapacity, Dock.MaxCapacity)]
    public int? Capacity { get; init; }

    /// <summary>Optional link to a pharmacy.</summary>
    public PharmacyId? PharmacyId { get; init; }

    [Required, Range(-90d, 90d)]
    public double? Latitude { get; init; }

    [Required, Range(-180d, 180d)]
    public double? Longitude { get; init; }
}

public sealed record CreateDockResponse(DockId Id);

public sealed record DockResponse
{
    public DockId Id { get; init; }
    public string? Name { get; init; }
    public int Capacity { get; init; }
    public PharmacyId? PharmacyId { get; init; }
    public double? Latitude { get; init; }
    public double? Longitude { get; init; }

    public static DockResponse From(Dock dock)
    {
        return new DockResponse()
        {
            Id = dock.Id,
            Name = dock.Name,
            Capacity = dock.Capacity,
            PharmacyId = dock.PharmacyId,
            Latitude = dock.Position.Latitude,
            Longitude = dock.Position.Longitude,
        };
    }
}

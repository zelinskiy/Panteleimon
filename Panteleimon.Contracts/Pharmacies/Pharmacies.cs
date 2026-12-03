using System.ComponentModel.DataAnnotations;
using Panteleimon.Domain.Errors;
using Panteleimon.Domain.Owners;
using Panteleimon.Domain.Pharmacies;

namespace Panteleimon.Contracts.Pharmacies;

[ErrorShape]
public sealed record CreatePharmacyRequest : ICreatePharmacyInput
{
    [Required]
    public OwnerId? OwnerId { get; init; }

    [Required, StringLength(Pharmacy.NameMaxLength)]
    public string? Name { get; init; }

    [Required, Range(-90d, 90d)]
    public double? Latitude { get; init; }

    [Required, Range(-180d, 180d)]
    public double? Longitude { get; init; }
}

public sealed record CreatePharmacyResponse(PharmacyId Id);

public sealed record PharmacyResponse
{
    public PharmacyId Id { get; init; }
    public string? Name { get; init; }
    public double? Latitude { get; init; }
    public double? Longitude { get; init; }

    public static PharmacyResponse From(Pharmacy pharmacy)
    {
        return new PharmacyResponse()
        {
            Id = pharmacy.Id,
            Name = pharmacy.Name,
            Latitude = pharmacy.Position.Latitude,
            Longitude = pharmacy.Position.Longitude,
        };
    }
}

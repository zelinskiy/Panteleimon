using Panteleimon.Domain.Errors;
using Panteleimon.Domain.Owners;
using System.ComponentModel.DataAnnotations;
using System.Security.Cryptography;

namespace Panteleimon.Domain.Pharmacies;


public interface ICreatePharmacyInput
{
    OwnerId? OwnerId { get; }
    string? Name { get; }
    double? Latitude { get; }
    double? Longitude { get; }
}

public sealed class Pharmacy : ICreatePharmacyInput
{
    public const int NameMaxLength = 250;

    public PharmacyId Id { get; private set; }

    /// <summary>Exactly one Owner.</summary>
    public OwnerId OwnerId { get; private set; }
    OwnerId? ICreatePharmacyInput.OwnerId => OwnerId;

    [Required, StringLength(NameMaxLength, MinimumLength = 1)]
    public string Name { get; private set; } = string.Empty;

    public GeoPosition Position { get; private set; } = null!;

    double? ICreatePharmacyInput.Latitude => Position.Latitude;
    double? ICreatePharmacyInput.Longitude => Position.Longitude;

    private Pharmacy() { } // EF

    public static Failure? CheckName(string? name) => (name?.Trim().Length ?? 0) switch
    {
        0 => Failures.TextEmpty(),
        > NameMaxLength => Failures.TextTooLong(NameMaxLength),
        _ => null
    };

    public static Failure? CheckLatitude(double? value) => CheckRange(value, 90);

    public static Failure? CheckLongitude(double? value) => CheckRange(value, 180);

    // Written so that null and NaN also fail.
    private static Failure? CheckRange(double? value, double limit) =>
        value is { } v && v >= -limit && v <= limit ? null : Failures.OutOfRange(-limit, limit);

    /// <summary>Expects checked input; a violation here is a bug, so it throws.</summary>
    public static Pharmacy Create(ICreatePharmacyInput input)
    {
        if (input.OwnerId is not { } ownerId
            || CheckName(input.Name) is not null
            || CheckLatitude(input.Latitude) is not null
            || CheckLongitude(input.Longitude) is not null)
            throw new ArgumentException("Invalid pharmacy input.", nameof(input));

        return new Pharmacy
        {
            Id = PharmacyId.From(Guid.CreateVersion7()),
            OwnerId = ownerId,
            Name = input.Name!.Trim(),
            Position = GeoPosition.From(
                input.Latitude!.Value,
                input.Longitude!.Value)
        };
    }
}

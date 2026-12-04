using Panteleimon.Domain.Pharmacies;
using Panteleimon.Domain.Errors;
using System.ComponentModel.DataAnnotations;

namespace Panteleimon.Domain.Docks;


public interface ICreateDockInput
{
    string? Name { get; }
    int? Capacity { get; }
    PharmacyId? PharmacyId { get; }
    double? Latitude { get; }
    double? Longitude { get; }
}

/// <summary>
/// A docking station where vehicles charge, are loaded and start missions (ORG-005).
/// May be linked to a Pharmacy; the link is optional.
/// </summary>
public sealed class Dock : ICreateDockInput
{
    public const int NameMaxLength = 250;
    public const int MinCapacity = 1;
    public const int MaxCapacity = 1000;

    public DockId Id { get; private set; }

    [Required, StringLength(NameMaxLength, MinimumLength = 1)]
    public string Name { get; private set; } = string.Empty;

    /// <summary>How many vehicles the dock can host at once.</summary>
    [Range(MinCapacity, MaxCapacity)]
    public int Capacity { get; private set; }
    int? ICreateDockInput.Capacity => Capacity;

    /// <summary>Optional: the pharmacy this dock serves, if any.</summary>
    public PharmacyId? PharmacyId { get; private set; }

    public GeoPosition Position { get; private set; } = null!;

    double? ICreateDockInput.Latitude => Position.Latitude;
    double? ICreateDockInput.Longitude => Position.Longitude;

    private Dock() { } // EF

    public static Failure? CheckName(string? name) => (name?.Trim().Length ?? 0) switch
    {
        0 => Failures.TextEmpty(),
        > NameMaxLength => Failures.TextTooLong(NameMaxLength),
        _ => null
    };

    public static Failure? CheckCapacity(int? capacity) => capacity switch
    {
        null or < MinCapacity or > MaxCapacity => Failures.OutOfRange(MinCapacity, MaxCapacity),
        _ => null
    };

    public static Failure? CheckLatitude(double? value) => GeoPosition.CheckLatitude(value);

    public static Failure? CheckLongitude(double? value) => GeoPosition.CheckLongitude(value);

    /// <summary>Expects checked input; a violation here is a bug, so it throws.</summary>
    public static Dock Create(ICreateDockInput input)
    {
        if (CheckName(input.Name) is not null
            || CheckCapacity(input.Capacity) is not null
            || CheckLatitude(input.Latitude) is not null
            || CheckLongitude(input.Longitude) is not null)
            throw new ArgumentException("Invalid dock input.", nameof(input));

        return new Dock
        {
            Id = DockId.From(Guid.CreateVersion7()),
            Name = input.Name!.Trim(),
            Capacity = input.Capacity!.Value,
            PharmacyId = input.PharmacyId,
            Position = GeoPosition.From(
                input.Latitude!.Value,
                input.Longitude!.Value)
        };
    }
}

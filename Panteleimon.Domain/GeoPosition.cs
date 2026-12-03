using Panteleimon.Domain.Errors;

namespace Panteleimon.Domain;

/// <summary>A WGS84 position.</summary>
public sealed record GeoPosition
{
    public double Latitude { get; private init; }
    public double Longitude { get; private init; }

    private GeoPosition() { } // EF and From

    public static Failure? CheckLatitude(double? value) => CheckRange(value, 90);
    public static Failure? CheckLongitude(double? value) => CheckRange(value, 180);

    public static GeoPosition From(double latitude, double longitude) =>
        CheckLatitude(latitude) is null && CheckLongitude(longitude) is null
            ? new GeoPosition { Latitude = latitude, Longitude = longitude }
            : throw new ArgumentOutOfRangeException(nameof(latitude), "Coordinates were not validated.");

    // Written so that null and NaN also fail.
    private static Failure? CheckRange(double? value, double limit) =>
        value is { } v && v >= -limit && v <= limit ? null : Failures.OutOfRange(-limit, limit);
}
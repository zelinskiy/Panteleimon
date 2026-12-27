using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using NetTopologySuite.Geometries;
using Panteleimon.Domain;
using Panteleimon.Domain.Areas;

namespace Panteleimon.Application.Persistence;

internal sealed class OperationalAreaConfiguration : IEntityTypeConfiguration<OperationalArea>
{
    private const int Wgs84 = 4326;

    public void Configure(EntityTypeBuilder<OperationalArea> builder)
    {
        builder.ToTable("operational_areas");

        builder.Property(a => a.Boundary)
            .HasColumnType($"geography (polygon, {Wgs84})")
            .HasConversion(
                new ValueConverter<IReadOnlyList<GeoPosition>, Polygon>(
                    ring => ToPolygon(ring),
                    polygon => ToRing(polygon)),
                new ValueComparer<IReadOnlyList<GeoPosition>>(
                    (a, b) => a!.SequenceEqual(b!),
                    ring => ring.Aggregate(0, (hash, p) => HashCode.Combine(hash, p)),
                    ring => ring.ToArray()));
    }

    // NTS is (x, y) = (longitude, latitude).
    private static Polygon ToPolygon(IReadOnlyList<GeoPosition> ring) =>
        new(new LinearRing([.. ring.Select(p => new Coordinate(p.Longitude, p.Latitude))]))
        {
            SRID = Wgs84
        };

    private static IReadOnlyList<GeoPosition> ToRing(Polygon polygon) =>
        [.. polygon.ExteriorRing.Coordinates.Select(c => GeoPosition.From(latitude: c.Y, longitude: c.X))];
}

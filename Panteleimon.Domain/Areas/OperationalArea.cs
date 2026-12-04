using CSharpFunctionalExtensions;

using Panteleimon.Domain.Errors;

namespace Panteleimon.Domain.Areas;

/// <summary>
/// A geographically bounded unit in which delivery is permitted (SRS ORG-004).
/// The boundary is stored as a closed, counter-clockwise ring of WGS84 vertices.
/// No-go zones are deferred until spatial queries are implemented.
/// </summary>
public sealed class OperationalArea
{
    public const int MinVertices = 3;

    public OperationalAreaId Id { get; private set; }

    /// <summary>Closed ring (first vertex repeated at the end), CCW for SQL Server geography.</summary>
    public IReadOnlyList<GeoPosition> Boundary { get; private set; } = [];

    private OperationalArea() { } // EF Core

    private OperationalArea(OperationalAreaId id, IReadOnlyList<GeoPosition> ring)
    {
        Id = id;
        Boundary = ring;
    }

    public static Result<OperationalArea, Failure> Create(IReadOnlyList<GeoPosition> vertices)
    {
        var ring = ToRing(vertices);

        if (CheckRing(ring) is { } failure)
            return failure;

        return new OperationalArea(
            OperationalAreaId.From(Guid.CreateVersion7()), ToCcw(ring));
    }

    public UnitResult<Failure> Redraw(IReadOnlyList<GeoPosition> vertices)
    {
        var ring = ToRing(vertices);

        if (CheckRing(ring) is { } failure)
            return failure;

        Boundary = ToCcw(ring);
        return UnitResult.Success<Failure>();
    }

    // Accepts open or closed input, always returns a closed ring.
    private static GeoPosition[] ToRing(IReadOnlyList<GeoPosition> vertices)
    {
        var ring = vertices.ToList();

        if (ring.Count > 1 && SamePosition(ring[0], ring[^1]))
            ring.RemoveAt(ring.Count - 1);

        if (ring.Count > 0)
            ring.Add(ring[0]);

        return [.. ring];
    }

    private static Failure? CheckRing(GeoPosition[] ring)
    {
        var distinct = ring.Distinct().Count();

        // A closed ring repeats the first vertex, so n + 1 entries mean n distinct points.
        // Degenerate input like [A, A] (distinct == 1) must fail too.
        if (distinct < MinVertices && !(distinct == 1 && ring.Length == 2))
            return OperationalAreaErrors.TooFewPoints(MinVertices);

        return IsSimple(ring) ? null : OperationalAreaErrors.InvalidShape();
    }

    // Shoelace area: negative means clockwise, so reverse to get the CCW outer ring.
    private static GeoPosition[] ToCcw(GeoPosition[] ring) =>
        SignedArea(ring) < 0 ? [.. ring.Reverse()] : ring;

    private static double SignedArea(GeoPosition[] ring)
    {
        double sum = 0;

        for (var i = 0; i < ring.Length - 1; i++)
            sum += ring[i].Longitude * ring[i + 1].Latitude
                 - ring[i + 1].Longitude * ring[i].Latitude;

        return sum / 2;
    }

    // A valid boundary must be a simple ring: no self-intersections and no repeated
    // interior vertices. O(n^2) is fine for hand-drawn areas.
    private static bool IsSimple(GeoPosition[] ring)
    {
        var n = ring.Length - 1; // last == first

        if (n < MinVertices)
            return false;

        var distinct = new HashSet<(double, double)>();

        for (var i = 0; i < n; i++)
            if (!distinct.Add((ring[i].Latitude, ring[i].Longitude)))
                return false;

        for (var i = 0; i < n; i++)
            for (var j = i + 2; j < n; j++)
            {
                // Adjacent edges share an endpoint; the first and last edge are adjacent too.
                if (i == 0 && j == n - 1)
                    continue;

                if (SegmentsIntersect(ring[i], ring[i + 1], ring[j], ring[j + 1]))
                    return false;
            }

        return true;
    }

    private static bool SegmentsIntersect(
        GeoPosition a, GeoPosition b, GeoPosition c, GeoPosition d)
    {
        var o1 = Orientation(a, b, c);
        var o2 = Orientation(a, b, d);
        var o3 = Orientation(c, d, a);
        var o4 = Orientation(c, d, b);

        if (o1 != o2 && o3 != o4)
            return true;

        return OnSegment(a, c, b) || OnSegment(a, d, b)
            || OnSegment(c, a, d) || OnSegment(c, b, d);
    }

    private static int Orientation(GeoPosition p, GeoPosition q, GeoPosition r)
    {
        var cross = (q.Latitude - p.Latitude) * (r.Longitude - q.Longitude)
                  - (q.Longitude - p.Longitude) * (r.Latitude - q.Latitude);

        return cross.CompareTo(0) switch
        {
            > 0 => 1,  // clockwise
            < 0 => 2,  // counter-clockwise
            _ => 0,    // collinear
        };
    }

    private static bool OnSegment(GeoPosition p, GeoPosition q, GeoPosition r) =>
        Orientation(p, q, r) == 0
        && q.Longitude <= Math.Max(p.Longitude, r.Longitude)
        && q.Longitude >= Math.Min(p.Longitude, r.Longitude)
        && q.Latitude <= Math.Max(p.Latitude, r.Latitude)
        && q.Latitude >= Math.Min(p.Latitude, r.Latitude);

    private static bool SamePosition(GeoPosition a, GeoPosition b) =>
        a.Latitude == b.Latitude && a.Longitude == b.Longitude;
}

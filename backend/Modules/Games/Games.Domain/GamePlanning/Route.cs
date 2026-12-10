using Games.Domain.Challenges;

namespace Games.Domain.GamePlanning;

// The straight segment from the start of a plan to its end. Over the short distances of a plan the
// Earth is treated as flat around the segment.
public sealed record Route
{
    private const double MaxDistanceInMeters = 500;

    private readonly Location _start;
    private readonly Location _end;

    public Route(Location start, Location end)
    {
        _start = start;
        _end = end;
    }

    // Where along the route the location projects: 0 at the start, 1 at the end, and outside that
    // range when the location is before the start or past the end. A route that starts and ends at
    // the same point has no direction, so every location projects to 0.
    public double Projection(Location location)
    {
        // A degree of longitude is shorter than a degree of latitude by the cosine of the latitude.
        var longitudeScale = Math.Cos((_start.Latitude + _end.Latitude) / 2 * Math.PI / 180);
        var routeX = (_end.Longitude - _start.Longitude) * longitudeScale;
        var routeY = _end.Latitude - _start.Latitude;
        var squaredLength = routeX * routeX + routeY * routeY;
        if (squaredLength == 0)
        {
            return 0;
        }

        var locationX = (location.Longitude - _start.Longitude) * longitudeScale;
        var locationY = location.Latitude - _start.Latitude;

        return (locationX * routeX + locationY * routeY) / squaredLength;
    }

    // Close enough to the route for a plan to include it.
    public bool IsNear(Location location)
    {
        var projection = Projection(location);
        if (projection < 0 || projection > 1)
        {
            return false;
        }

        var closestPoint = new Location(
            _start.Latitude + projection * (_end.Latitude - _start.Latitude),
            _start.Longitude + projection * (_end.Longitude - _start.Longitude));

        return closestPoint.DistanceTo(location) <= MaxDistanceInMeters;
    }
}

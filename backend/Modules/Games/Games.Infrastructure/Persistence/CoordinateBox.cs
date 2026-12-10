using Games.Domain.Challenges;

namespace Games.Infrastructure.Persistence;

// A box of latitudes and longitudes twice as wide as the circle around a location, so the exact
// distance computed after the query never misses a row the box left out. A degree of longitude
// shrinks towards the poles, so its half-width grows there.
internal sealed record CoordinateBox(double MinLatitude, double MaxLatitude, double MinLongitude, double MaxLongitude)
{
    private const double MetersPerDegreeOfLatitude = Math.PI * 6_371_000 / 180;

    public static CoordinateBox Around(Location location, double radiusInMeters)
    {
        var latitudeDelta = 2 * radiusInMeters / MetersPerDegreeOfLatitude;
        var longitudeDelta = latitudeDelta / Math.Max(Math.Cos(location.Latitude * Math.PI / 180), 0.01);

        return new CoordinateBox(
            location.Latitude - latitudeDelta,
            location.Latitude + latitudeDelta,
            location.Longitude - longitudeDelta,
            location.Longitude + longitudeDelta);
    }
}

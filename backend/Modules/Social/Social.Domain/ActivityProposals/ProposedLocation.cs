using Shared.Domain.Exceptions;

namespace Social.Domain.ActivityProposals;

// An additional place to visit that is not a tour: a name and, optionally, a point on the map (P2).
public sealed record ProposedLocation
{
    private const int MaxNameLength = 200;
    private const double MaxLatitude = 90;
    private const double MaxLongitude = 180;

    public string Name { get; private init; }
    public double? Latitude { get; private init; }
    public double? Longitude { get; private init; }

    private ProposedLocation()
    {
        Name = null!;
    }

    public ProposedLocation(string name, double? latitude, double? longitude)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new DomainException("A proposed location requires a name.");
        }
        if (name.Length > MaxNameLength)
        {
            throw new DomainException($"The name of a proposed location can have at most {MaxNameLength} characters.");
        }
        if (latitude.HasValue != longitude.HasValue)
        {
            throw new DomainException("A point on the map requires both a latitude and a longitude.");
        }
        EnsureWithinRange(latitude, MaxLatitude, "latitude");
        EnsureWithinRange(longitude, MaxLongitude, "longitude");

        Name = name;
        Latitude = latitude;
        Longitude = longitude;
    }

    private static void EnsureWithinRange(double? value, double max, string coordinateName)
    {
        if (value < -max || value > max)
        {
            throw new DomainException($"A {coordinateName} must be between -{max} and {max}.");
        }
    }
}

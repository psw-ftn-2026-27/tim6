using Shared.Domain.Exceptions;

namespace Social.Domain.Trips;

// A named place on the map. It is fixed when the trip is created (P1, P6).
public sealed record Destination
{
    private const double MaxLatitude = 90;
    private const double MaxLongitude = 180;

    public string Name { get; private init; }
    public double Latitude { get; private init; }
    public double Longitude { get; private init; }

    private Destination()
    {
        Name = null!;
    }

    public Destination(string name, double latitude, double longitude)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new DomainException("A destination requires a name.");
        }
        if (latitude < -MaxLatitude || latitude > MaxLatitude)
        {
            throw new DomainException($"A latitude must be between -{MaxLatitude} and {MaxLatitude}.");
        }
        if (longitude < -MaxLongitude || longitude > MaxLongitude)
        {
            throw new DomainException($"A longitude must be between -{MaxLongitude} and {MaxLongitude}.");
        }

        Name = name;
        Latitude = latitude;
        Longitude = longitude;
    }
}

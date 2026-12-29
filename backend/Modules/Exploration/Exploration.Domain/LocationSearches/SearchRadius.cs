using Shared.Domain.Exceptions;

namespace Exploration.Domain.LocationSearches;

public sealed record SearchRadius
{
    private const int MetersInKilometer = 1000;
    private static readonly int[] AllowedKilometers = [1, 5, 10];

    public int Kilometers { get; private init; }

    private SearchRadius() { }

    public SearchRadius(int kilometers)
    {
        if (!AllowedKilometers.Contains(kilometers))
        {
            throw new DomainException("A search radius must be 1, 5 or 10 km.");
        }

        Kilometers = kilometers;
    }

    public bool Covers(double distanceInMeters)
    {
        return distanceInMeters <= Kilometers * MetersInKilometer;
    }
}

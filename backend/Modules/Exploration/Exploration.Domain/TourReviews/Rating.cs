using Shared.Domain.Exceptions;

namespace Exploration.Domain.TourReviews;

public sealed record Rating
{
    private const int Lowest = 1;
    private const int Highest = 5;

    public int Value { get; private init; }

    private Rating() { }

    public Rating(int value)
    {
        if (value < Lowest || value > Highest)
        {
            throw new DomainException($"A rating is a whole number from {Lowest} to {Highest}.");
        }

        Value = value;
    }
}

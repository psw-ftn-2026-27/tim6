using Shared.Domain.Exceptions;

namespace Exploration.Domain.LocationSearches;

public sealed record PriceRange
{
    public int? Minimum { get; private init; }
    public int? Maximum { get; private init; }

    private PriceRange() { }

    public PriceRange(int? minimum, int? maximum)
    {
        if (minimum < 0 || maximum < 0)
        {
            throw new DomainException("A price range cannot have a negative bound.");
        }
        if (minimum > maximum)
        {
            throw new DomainException("A price range cannot have a minimum greater than its maximum.");
        }

        Minimum = minimum;
        Maximum = maximum;
    }

    public bool Includes(int? price)
    {
        if (Minimum is null && Maximum is null)
        {
            return true;
        }
        if (price is null)
        {
            return false;
        }

        return (Minimum is null || price >= Minimum) && (Maximum is null || price <= Maximum);
    }
}

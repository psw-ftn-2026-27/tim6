using Shared.Domain.Exceptions;

namespace Payment.Domain.Discounts;

public sealed record DiscountTiers
{
    // The percentage for the remaining purchases is the fourth and last tier.
    private const int MaxItems = 3;

    private readonly List<DiscountTier> _items = [];

    public IReadOnlyList<DiscountTier> Items => _items.AsReadOnly();
    public int RemainingPercentage { get; private init; }

    private DiscountTiers() { }

    public DiscountTiers(IReadOnlyList<DiscountTier> items, int remainingPercentage)
    {
        if (items.Count is < 1 or > MaxItems)
        {
            throw new DomainException($"A tiered discount has between 1 and {MaxItems} tiers with a number of buyers.");
        }

        if (remainingPercentage is < 0 or > 100)
        {
            throw new DomainException("Enter a discount for the remaining purchases between 0% and 100%.");
        }

        if (!IsDecreasing([.. items.Select(item => item.Percentage), remainingPercentage]))
        {
            throw new DomainException("Each next tier must have a lower percentage than the previous one.");
        }

        _items.AddRange(items);
        RemainingPercentage = remainingPercentage;
    }

    // The valid tier is the first one with a free seat.
    public int PercentageAfter(int takenSeatCount)
    {
        return FindValidTier(takenSeatCount)?.Percentage ?? RemainingPercentage;
    }

    // Null when all tiers are full, because the remaining percentage has no limit of buyers.
    public int? RemainingSeatsAfter(int takenSeatCount)
    {
        var validTier = FindValidTier(takenSeatCount);
        return validTier is null ? null : SeatsThrough(validTier) - takenSeatCount;
    }

    private DiscountTier? FindValidTier(int takenSeatCount)
    {
        return _items.FirstOrDefault(tier => takenSeatCount < SeatsThrough(tier));
    }

    private int SeatsThrough(DiscountTier tier)
    {
        return _items.Take(_items.IndexOf(tier) + 1).Sum(item => item.BuyerCount);
    }

    private static bool IsDecreasing(List<int> percentages)
    {
        return percentages
            .Zip(percentages.Skip(1), (previous, next) => next < previous)
            .All(isLower => isLower);
    }
}

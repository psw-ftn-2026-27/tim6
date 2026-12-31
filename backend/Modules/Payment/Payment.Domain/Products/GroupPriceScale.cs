using Shared.Domain.Exceptions;

namespace Payment.Domain.Products;

public sealed record GroupPriceScale
{
    private readonly List<GroupPriceTier> _tiers = [];

    // Ordered by the smallest number of participants.
    public IReadOnlyList<GroupPriceTier> Tiers => _tiers.AsReadOnly();

    private GroupPriceScale() { }

    public GroupPriceScale(IReadOnlyCollection<GroupPriceTier> tiers)
    {
        if (tiers.Count == 0)
        {
            throw new DomainException("A group price scale has at least one tier.");
        }

        var ordered = tiers.OrderBy(tier => tier.MinParticipants).ToList();
        EnsureLargerGroupsKeepTheDiscount(ordered);

        _tiers.AddRange(ordered);
    }

    // The only place that compares the group price with the current price, so the offer and
    // the group purchase always show and charge the same amount. The group price is rounded up.
    public int PricePerPersonFor(int regularPrice, int currentPrice, int groupSize)
    {
        var reachedTier = _tiers.LastOrDefault(tier => tier.MinParticipants <= groupSize);
        if (reachedTier is null)
        {
            return currentPrice;
        }

        var tierPrice = (int)Math.Ceiling(regularPrice * (100m - reachedTier.Percentage) / 100m);
        return Math.Min(currentPrice, tierPrice);
    }

    private static void EnsureLargerGroupsKeepTheDiscount(List<GroupPriceTier> ordered)
    {
        foreach (var (smaller, larger) in ordered.Zip(ordered.Skip(1)))
        {
            if (smaller.MinParticipants == larger.MinParticipants)
            {
                throw new DomainException("Two tiers cannot have the same number of participants.");
            }

            if (larger.Percentage < smaller.Percentage)
            {
                throw new DomainException("A larger group cannot have a lower discount than a smaller one.");
            }
        }
    }
}

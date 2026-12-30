using Payment.Domain.Discounts;

namespace Payment.Application.DiscountAuthoring;

public sealed record DiscountTiersDto(List<DiscountTierDto> Items, int RemainingPercentage)
{
    public static DiscountTiersDto? From(DiscountTiers? tiers)
    {
        if (tiers is null)
        {
            return null;
        }

        return new DiscountTiersDto(
            tiers.Items.Select(item => new DiscountTierDto(item.BuyerCount, item.Percentage)).ToList(),
            tiers.RemainingPercentage);
    }
}

using Shared.Domain.Exceptions;

namespace Payment.Domain.Discounts;

public sealed record DiscountTier
{
    public int BuyerCount { get; private init; }
    public int Percentage { get; private init; }

    private DiscountTier() { }

    public DiscountTier(int buyerCount, int percentage)
    {
        if (buyerCount < 1)
        {
            throw new DomainException("A discount tier applies to at least one buyer.");
        }

        if (percentage is < 1 or > 100)
        {
            throw new DomainException("Enter a tier discount between 1% and 100%.");
        }

        BuyerCount = buyerCount;
        Percentage = percentage;
    }
}

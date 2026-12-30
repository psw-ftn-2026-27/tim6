using Payment.Domain.GiftCards;
using Payment.Domain.Products;
using Payment.Domain.Wallets;
using Shared.Domain.Exceptions;

namespace Payment.Domain.GroupPurchases;

public sealed class ShareIssuer
{
    public Share Issue(int amount, Product product, Wallet wallet, GiftCard? giftCard, DateTime now)
    {
        giftCard?.EnsureCanBeRedeemed(wallet.UserId, now);

        if (amount < product.Price / 4m)
        {
            throw new DomainException("A share must be at least a quarter of the regular tour price.");
        }

        if (amount > wallet.Balance() + (giftCard?.Amount ?? 0))
        {
            throw new DomainException("A share cannot exceed the wallet balance and the chosen gift card together.");
        }

        return new Share(amount, giftCard?.Id);
    }
}

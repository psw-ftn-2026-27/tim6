using Payment.Domain.Wallets;

namespace Payment.Domain.GiftCards;

public sealed class GiftCardIssuer
{
    public GiftCard Issue(Wallet senderWallet, GiftCardSendingDetails details)
    {
        var giftCard = new GiftCard(
            senderWallet.UserId,
            details.RecipientId,
            details.Amount,
            details.Message,
            details.CreatedAt);
            
        senderWallet.Spend(details.Amount, details.CreatedAt);

        return giftCard;
    }
}

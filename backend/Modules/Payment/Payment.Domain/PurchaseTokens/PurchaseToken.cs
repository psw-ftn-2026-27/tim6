using Shared.Domain;

namespace Payment.Domain.PurchaseTokens;

public sealed class PurchaseToken : AggregateRoot
{
    public Guid UserId { get; private set; }
    public Guid EntityId { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public DateTime PurchasedAt { get; private set; }
    public Guid? CouponId { get; private set; }
    public int CouponDiscount { get; private set; }
    public Guid OwnerId { get; private set; }
    public int PriceAfterCoupon { get; private set; }

    // Purchases made before this price was recorded have none.
    public int? RegularPrice { get; private set; }

    private PurchaseToken() { }

    public PurchaseToken(
        Guid userId,
        Guid entityId,
        string name,
        DateTime purchasedAt,
        Guid ownerId,
        int priceAfterCoupon,
        Guid? couponId = null,
        int couponDiscount = 0,
        int? regularPrice = null) : base(Guid.NewGuid())
    {
        UserId = userId;
        EntityId = entityId;
        Name = name;
        PurchasedAt = purchasedAt;
        CouponId = couponId;
        CouponDiscount = couponDiscount;
        OwnerId = ownerId;
        PriceAfterCoupon = priceAfterCoupon;
        RegularPrice = regularPrice;
    }

    public int Savings(int walletCharge)
    {
        if (RegularPrice is not null)
        {
            return RegularPrice.Value - walletCharge;
        }

        // The oldest purchases have neither an owner nor a price after the coupon recorded,
        // so what a gift card covered is not known.
        if (OwnerId == Guid.Empty)
        {
            return CouponDiscount;
        }

        return CouponDiscount + PriceAfterCoupon - walletCharge;
    }
}

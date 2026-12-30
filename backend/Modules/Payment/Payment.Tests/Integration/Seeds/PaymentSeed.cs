namespace Payment.Tests.Integration.Seeds;

internal static class PaymentSeed
{
    public static object[] All =>
        [.. WalletSeed.All, .. GiftCardSeed.All, .. ProductSeed.All, .. CouponSeed.All, .. DiscountSeed.All, .. CartSeed.All, .. PurchaseTokenSeed.All, .. GroupPurchaseSeed.All];
}

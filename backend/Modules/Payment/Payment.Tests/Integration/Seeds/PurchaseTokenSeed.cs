using Payment.Domain.PurchaseTokens;

namespace Payment.Tests.Integration.Seeds;

internal static class PurchaseTokenSeed
{
    public static readonly PurchaseToken ReturningBuyersWithdrawnTour = new(WalletSeed.ReturningBuyer, ProductSeed.WithdrawnTour.EntityId, ProductSeed.WithdrawnTour.Name, WalletSeed.ReturningBuyersPurchaseTime, ProductSeed.WithdrawnTour.OwnerId, ProductSeed.WithdrawnTour.Price);
    public static readonly PurchaseToken ReturningBuyersFreeTour = new(WalletSeed.ReturningBuyer, ProductSeed.FreeTourInOffer.EntityId, ProductSeed.FreeTourInOffer.Name, WalletSeed.ReturningBuyersPurchaseTime, ProductSeed.FreeTourInOffer.OwnerId, ProductSeed.FreeTourInOffer.Price);
    public static readonly PurchaseToken DemoExplorersPaidTour = new(WalletSeed.IdentityDemoExplorer, ProductSeed.PaidTourInOffer.EntityId, ProductSeed.PaidTourInOffer.Name, WalletSeed.DemoExplorersPurchaseTime, ProductSeed.PaidTourInOffer.OwnerId, ProductSeed.PaidTourInOffer.Price);
    public static readonly PurchaseToken SalesBuyersCouponTourWithCoupon = new(WalletSeed.SalesBuyer, ProductSeed.SalesAuthorsTourSoldWithAndWithoutCoupon.EntityId, ProductSeed.SalesAuthorsTourSoldWithAndWithoutCoupon.Name, WalletSeed.SalesBuyersPurchaseTime, ProductSeed.SalesAuthor, 180, CouponSeed.SalesAuthorsCouponRedeemedBySalesBuyer.Id, 20);
    public static readonly PurchaseToken SecondSalesBuyersCouponTourWithoutCoupon = new(WalletSeed.SecondSalesBuyer, ProductSeed.SalesAuthorsTourSoldWithAndWithoutCoupon.EntityId, ProductSeed.SalesAuthorsTourSoldWithAndWithoutCoupon.Name, WalletSeed.SalesBuyersPurchaseTime, ProductSeed.SalesAuthor, 200);
    public static readonly PurchaseToken SalesBuyersTiedTour = new(WalletSeed.SalesBuyer, ProductSeed.SalesAuthorsTourSoldAsOftenAsTheCouponTour.EntityId, ProductSeed.SalesAuthorsTourSoldAsOftenAsTheCouponTour.Name, WalletSeed.SalesBuyersPurchaseTime, ProductSeed.SalesAuthor, 100);
    public static readonly PurchaseToken SecondSalesBuyersTiedTour = new(WalletSeed.SecondSalesBuyer, ProductSeed.SalesAuthorsTourSoldAsOftenAsTheCouponTour.EntityId, ProductSeed.SalesAuthorsTourSoldAsOftenAsTheCouponTour.Name, WalletSeed.SalesBuyersPurchaseTime, ProductSeed.SalesAuthor, 100);
    public static readonly PurchaseToken SalesBuyersFreeTour = new(WalletSeed.SalesBuyer, ProductSeed.SalesAuthorsFreeSoldTour.EntityId, ProductSeed.SalesAuthorsFreeSoldTour.Name, WalletSeed.SalesBuyersPurchaseTime, ProductSeed.SalesAuthor, 0);
    public static readonly PurchaseToken SecondSalesBuyersWithdrawnTour = new(WalletSeed.SecondSalesBuyer, ProductSeed.SalesAuthorsWithdrawnSoldTour.EntityId, ProductSeed.SalesAuthorsWithdrawnSoldTour.Name, WalletSeed.SalesBuyersPurchaseTime, ProductSeed.SalesAuthor, 150);

    public static PurchaseToken[] All =>
    [
        ReturningBuyersWithdrawnTour,
        ReturningBuyersFreeTour,
        DemoExplorersPaidTour,
        SalesBuyersCouponTourWithCoupon,
        SecondSalesBuyersCouponTourWithoutCoupon,
        SalesBuyersTiedTour,
        SecondSalesBuyersTiedTour,
        SalesBuyersFreeTour,
        SecondSalesBuyersWithdrawnTour
    ];
}

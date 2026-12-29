using Payment.Domain.PurchaseTokens;

namespace Payment.Tests.Integration.Seeds;

internal static class PurchaseTokenSeed
{
    private static readonly DateTime StartOfToday = DateTime.UtcNow.Date;

    public static readonly PurchaseToken ReturningBuyersWithdrawnTour = new(WalletSeed.ReturningBuyer, ProductSeed.WithdrawnTour.EntityId, ProductSeed.WithdrawnTour.Name, WalletSeed.ReturningBuyersPurchaseTime, ProductSeed.WithdrawnTour.OwnerId, ProductSeed.WithdrawnTour.Price);
    public static readonly PurchaseToken ReturningBuyersFreeTour = new(WalletSeed.ReturningBuyer, ProductSeed.FreeTourInOffer.EntityId, ProductSeed.FreeTourInOffer.Name, WalletSeed.ReturningBuyersPurchaseTime, ProductSeed.FreeTourInOffer.OwnerId, ProductSeed.FreeTourInOffer.Price);
    public static readonly PurchaseToken DemoExplorersPaidTour = new(WalletSeed.IdentityDemoExplorer, ProductSeed.PaidTourInOffer.EntityId, ProductSeed.PaidTourInOffer.Name, WalletSeed.DemoExplorersPurchaseTime, ProductSeed.PaidTourInOffer.OwnerId, ProductSeed.PaidTourInOffer.Price);

    public static readonly PurchaseToken LongOfferedTourBoughtAtStartOfSixteenDaysAgo = new(WalletSeed.ReturningBuyer, ProductSeed.ExplorersLongOfferedTour.EntityId, ProductSeed.ExplorersLongOfferedTour.Name, StartOfToday.AddDays(-16), ProductSeed.ExplorersLongOfferedTour.OwnerId, ProductSeed.ExplorersLongOfferedTour.Price);
    public static readonly PurchaseToken LongOfferedTourBoughtAtEndOfThirteenDaysAgo = new(WalletSeed.UnderfundedBuyer, ProductSeed.ExplorersLongOfferedTour.EntityId, ProductSeed.ExplorersLongOfferedTour.Name, StartOfToday.AddDays(-12).AddMinutes(-1), ProductSeed.ExplorersLongOfferedTour.OwnerId, ProductSeed.ExplorersLongOfferedTour.Price);
    public static readonly PurchaseToken LongOfferedTourBoughtAtStartOfTwelveDaysAgo = new(WalletSeed.WalletlessBuyer, ProductSeed.ExplorersLongOfferedTour.EntityId, ProductSeed.ExplorersLongOfferedTour.Name, StartOfToday.AddDays(-12), ProductSeed.ExplorersLongOfferedTour.OwnerId, ProductSeed.ExplorersLongOfferedTour.Price);
    public static readonly PurchaseToken LongOfferedTourBoughtAtEndOfNineDaysAgo = new(WalletSeed.MultiAuthorBuyer, ProductSeed.ExplorersLongOfferedTour.EntityId, ProductSeed.ExplorersLongOfferedTour.Name, StartOfToday.AddDays(-8).AddMinutes(-1), ProductSeed.ExplorersLongOfferedTour.OwnerId, ProductSeed.ExplorersLongOfferedTour.Price);
    public static readonly PurchaseToken LongOfferedTourBoughtAtStartOfEightDaysAgo = new(WalletSeed.ToppingUpExplorer, ProductSeed.ExplorersLongOfferedTour.EntityId, ProductSeed.ExplorersLongOfferedTour.Name, StartOfToday.AddDays(-8), ProductSeed.ExplorersLongOfferedTour.OwnerId, ProductSeed.ExplorersLongOfferedTour.Price);
    public static readonly PurchaseToken RecentlyOfferedTourBoughtAtEndOfThirteenDaysAgo = new(WalletSeed.ReturningBuyer, ProductSeed.ExplorersTourOfferedFifteenDaysAgo.EntityId, ProductSeed.ExplorersTourOfferedFifteenDaysAgo.Name, StartOfToday.AddDays(-12).AddMinutes(-1), ProductSeed.ExplorersTourOfferedFifteenDaysAgo.OwnerId, ProductSeed.ExplorersTourOfferedFifteenDaysAgo.Price);
    public static readonly PurchaseToken RecentlyOfferedTourBoughtAtStartOfTwelveDaysAgo = new(WalletSeed.UnderfundedBuyer, ProductSeed.ExplorersTourOfferedFifteenDaysAgo.EntityId, ProductSeed.ExplorersTourOfferedFifteenDaysAgo.Name, StartOfToday.AddDays(-12), ProductSeed.ExplorersTourOfferedFifteenDaysAgo.OwnerId, ProductSeed.ExplorersTourOfferedFifteenDaysAgo.Price);
    public static readonly PurchaseToken RecentlyOfferedTourBoughtTenDaysAgo = new(WalletSeed.WalletlessBuyer, ProductSeed.ExplorersTourOfferedFifteenDaysAgo.EntityId, ProductSeed.ExplorersTourOfferedFifteenDaysAgo.Name, StartOfToday.AddDays(-10).AddHours(12), ProductSeed.ExplorersTourOfferedFifteenDaysAgo.OwnerId, ProductSeed.ExplorersTourOfferedFifteenDaysAgo.Price);
    public static readonly PurchaseToken RecentlyOfferedTourBoughtAtStartOfEightDaysAgo = new(WalletSeed.MultiAuthorBuyer, ProductSeed.ExplorersTourOfferedFifteenDaysAgo.EntityId, ProductSeed.ExplorersTourOfferedFifteenDaysAgo.Name, StartOfToday.AddDays(-8), ProductSeed.ExplorersTourOfferedFifteenDaysAgo.OwnerId, ProductSeed.ExplorersTourOfferedFifteenDaysAgo.Price);
    public static readonly PurchaseToken SalesBuyersCouponTourWithCoupon = new(WalletSeed.SalesBuyer, ProductSeed.SalesAuthorsTourSoldWithAndWithoutCoupon.EntityId, ProductSeed.SalesAuthorsTourSoldWithAndWithoutCoupon.Name, WalletSeed.SalesBuyersPurchaseTime, ProductSeed.SalesAuthor, 180, CouponSeed.SalesAuthorsCouponRedeemedBySalesBuyer.Id, 20);
    public static readonly PurchaseToken SecondSalesBuyersCouponTourWithoutCoupon = new(WalletSeed.SecondSalesBuyer, ProductSeed.SalesAuthorsTourSoldWithAndWithoutCoupon.EntityId, ProductSeed.SalesAuthorsTourSoldWithAndWithoutCoupon.Name, WalletSeed.SalesBuyersPurchaseTime, ProductSeed.SalesAuthor, 200);
    public static readonly PurchaseToken SalesBuyersTiedTour = new(WalletSeed.SalesBuyer, ProductSeed.SalesAuthorsTourSoldAsOftenAsTheCouponTour.EntityId, ProductSeed.SalesAuthorsTourSoldAsOftenAsTheCouponTour.Name, WalletSeed.SalesBuyersPurchaseTime, ProductSeed.SalesAuthor, 100);
    public static readonly PurchaseToken SecondSalesBuyersTiedTour = new(WalletSeed.SecondSalesBuyer, ProductSeed.SalesAuthorsTourSoldAsOftenAsTheCouponTour.EntityId, ProductSeed.SalesAuthorsTourSoldAsOftenAsTheCouponTour.Name, WalletSeed.SalesBuyersPurchaseTime, ProductSeed.SalesAuthor, 100);
    public static readonly PurchaseToken SalesBuyersFreeTour = new(WalletSeed.SalesBuyer, ProductSeed.SalesAuthorsFreeSoldTour.EntityId, ProductSeed.SalesAuthorsFreeSoldTour.Name, WalletSeed.SalesBuyersPurchaseTime, ProductSeed.SalesAuthor, 0);
    public static readonly PurchaseToken SecondSalesBuyersWithdrawnTour = new(WalletSeed.SecondSalesBuyer, ProductSeed.SalesAuthorsWithdrawnSoldTour.EntityId, ProductSeed.SalesAuthorsWithdrawnSoldTour.Name, WalletSeed.SalesBuyersPurchaseTime, ProductSeed.SalesAuthor, 150);
    public static readonly PurchaseToken SavingBuyersTourBoughtAtHigherRegularPriceThanToday = new(WalletSeed.SavingBuyer, ProductSeed.PaidTourInOffer.EntityId, ProductSeed.PaidTourInOffer.Name, WalletSeed.SavingBuyersPurchaseTime, ProductSeed.PaidTourInOffer.OwnerId, 360, regularPrice: 400);
    public static readonly PurchaseToken SavingBuyersTourWithoutRecordedRegularPrice = new(WalletSeed.SavingBuyer, ProductSeed.SecondExplorersTourInOffer.EntityId, ProductSeed.SecondExplorersTourInOffer.Name, WalletSeed.SavingBuyersPurchaseTime, ProductSeed.SecondExplorersTourInOffer.OwnerId, 180, couponDiscount: 20);
    public static readonly PurchaseToken SavingBuyersFreeTour = new(WalletSeed.SavingBuyer, ProductSeed.FreeTourInOffer.EntityId, ProductSeed.FreeTourInOffer.Name, WalletSeed.SavingBuyersPurchaseTime, ProductSeed.FreeTourInOffer.OwnerId, 0, regularPrice: 0);

    public static PurchaseToken[] All =>
    [
        ReturningBuyersWithdrawnTour,
        ReturningBuyersFreeTour,
        DemoExplorersPaidTour,
        LongOfferedTourBoughtAtStartOfSixteenDaysAgo,
        LongOfferedTourBoughtAtEndOfThirteenDaysAgo,
        LongOfferedTourBoughtAtStartOfTwelveDaysAgo,
        LongOfferedTourBoughtAtEndOfNineDaysAgo,
        LongOfferedTourBoughtAtStartOfEightDaysAgo,
        RecentlyOfferedTourBoughtAtEndOfThirteenDaysAgo,
        RecentlyOfferedTourBoughtAtStartOfTwelveDaysAgo,
        RecentlyOfferedTourBoughtTenDaysAgo,
        RecentlyOfferedTourBoughtAtStartOfEightDaysAgo,
        SalesBuyersCouponTourWithCoupon,
        SecondSalesBuyersCouponTourWithoutCoupon,
        SalesBuyersTiedTour,
        SecondSalesBuyersTiedTour,
        SalesBuyersFreeTour,
        SecondSalesBuyersWithdrawnTour,
        SavingBuyersTourBoughtAtHigherRegularPriceThanToday,
        SavingBuyersTourWithoutRecordedRegularPrice,
        SavingBuyersFreeTour
    ];
}

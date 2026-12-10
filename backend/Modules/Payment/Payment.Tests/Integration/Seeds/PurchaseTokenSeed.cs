using Payment.Domain.PurchaseTokens;

namespace Payment.Tests.Integration.Seeds;

internal static class PurchaseTokenSeed
{
    private static readonly DateTime StartOfToday = DateTime.UtcNow.Date;

    public static readonly PurchaseToken ReturningBuyersWithdrawnTour = new(WalletSeed.ReturningBuyer, ProductSeed.WithdrawnTour.EntityId, ProductSeed.WithdrawnTour.Name, WalletSeed.ReturningBuyersPurchaseTime);
    public static readonly PurchaseToken ReturningBuyersFreeTour = new(WalletSeed.ReturningBuyer, ProductSeed.FreeTourInOffer.EntityId, ProductSeed.FreeTourInOffer.Name, WalletSeed.ReturningBuyersPurchaseTime);
    public static readonly PurchaseToken DemoExplorersPaidTour = new(WalletSeed.IdentityDemoExplorer, ProductSeed.PaidTourInOffer.EntityId, ProductSeed.PaidTourInOffer.Name, WalletSeed.DemoExplorersPurchaseTime);

    public static readonly PurchaseToken LongOfferedTourBoughtAtStartOfSixteenDaysAgo = new(WalletSeed.ReturningBuyer, ProductSeed.ExplorersLongOfferedTour.EntityId, ProductSeed.ExplorersLongOfferedTour.Name, StartOfToday.AddDays(-16));
    public static readonly PurchaseToken LongOfferedTourBoughtAtEndOfThirteenDaysAgo = new(WalletSeed.UnderfundedBuyer, ProductSeed.ExplorersLongOfferedTour.EntityId, ProductSeed.ExplorersLongOfferedTour.Name, StartOfToday.AddDays(-12).AddMinutes(-1));
    public static readonly PurchaseToken LongOfferedTourBoughtAtStartOfTwelveDaysAgo = new(WalletSeed.WalletlessBuyer, ProductSeed.ExplorersLongOfferedTour.EntityId, ProductSeed.ExplorersLongOfferedTour.Name, StartOfToday.AddDays(-12));
    public static readonly PurchaseToken LongOfferedTourBoughtAtEndOfNineDaysAgo = new(WalletSeed.MultiAuthorBuyer, ProductSeed.ExplorersLongOfferedTour.EntityId, ProductSeed.ExplorersLongOfferedTour.Name, StartOfToday.AddDays(-8).AddMinutes(-1));
    public static readonly PurchaseToken LongOfferedTourBoughtAtStartOfEightDaysAgo = new(WalletSeed.ToppingUpExplorer, ProductSeed.ExplorersLongOfferedTour.EntityId, ProductSeed.ExplorersLongOfferedTour.Name, StartOfToday.AddDays(-8));
    public static readonly PurchaseToken RecentlyOfferedTourBoughtAtEndOfThirteenDaysAgo = new(WalletSeed.ReturningBuyer, ProductSeed.ExplorersTourOfferedFifteenDaysAgo.EntityId, ProductSeed.ExplorersTourOfferedFifteenDaysAgo.Name, StartOfToday.AddDays(-12).AddMinutes(-1));
    public static readonly PurchaseToken RecentlyOfferedTourBoughtAtStartOfTwelveDaysAgo = new(WalletSeed.UnderfundedBuyer, ProductSeed.ExplorersTourOfferedFifteenDaysAgo.EntityId, ProductSeed.ExplorersTourOfferedFifteenDaysAgo.Name, StartOfToday.AddDays(-12));
    public static readonly PurchaseToken RecentlyOfferedTourBoughtTenDaysAgo = new(WalletSeed.WalletlessBuyer, ProductSeed.ExplorersTourOfferedFifteenDaysAgo.EntityId, ProductSeed.ExplorersTourOfferedFifteenDaysAgo.Name, StartOfToday.AddDays(-10).AddHours(12));
    public static readonly PurchaseToken RecentlyOfferedTourBoughtAtStartOfEightDaysAgo = new(WalletSeed.MultiAuthorBuyer, ProductSeed.ExplorersTourOfferedFifteenDaysAgo.EntityId, ProductSeed.ExplorersTourOfferedFifteenDaysAgo.Name, StartOfToday.AddDays(-8));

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
        RecentlyOfferedTourBoughtAtStartOfEightDaysAgo
    ];
}

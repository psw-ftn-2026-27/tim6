using Payment.Domain.Discounts;
using Shared.Tests;

namespace Payment.Tests.Integration.Seeds;

internal static class DiscountSeed
{
    public static readonly Discount ExplorersScheduledDiscount;
    public static readonly Discount ExplorersActiveDiscount;
    public static readonly Discount ExplorersEndedDiscount;
    public static readonly Discount ExplorersEndedEarlyDiscount;
    public static readonly Discount SecondExplorersScheduledDiscount;
    public static readonly Discount WalletlessAuthorsActiveDiscountOnOddPrice;
    public static readonly Discount WalletlessAuthorsEndedDiscount;
    public static readonly Discount ExplorersEndedDiscountOnTwoTours;
    public static readonly Discount ExplorersScheduledTieredDiscount;
    public static readonly Discount ExplorersEndedTieredDiscount;
    public static readonly Discount ActiveDiscountOnTourWithGroupPrice;
    public static readonly Discount ActiveTieredDiscountOnTourWithGroupPrice;
    public static readonly Discount ActiveTieredDiscountOnThreeTours;

    static DiscountSeed()
    {
        var today = DateOnly.FromDateTime(DateTime.UtcNow);

        ExplorersScheduledDiscount = new(
            WellKnownUsers.Explorer,
            [ProductSeed.FreeTourInOffer.Id],
            20,
            new DiscountPeriod(today.AddDays(10), today.AddDays(15)),
            today);

        ExplorersActiveDiscount = new(
            WellKnownUsers.Explorer,
            [ProductSeed.PaidTourInOffer.Id],
            15,
            new DiscountPeriod(today.AddDays(-2), today.AddDays(3)),
            today.AddDays(-2));

        ExplorersEndedDiscount = new(
            WellKnownUsers.Explorer,
            [ProductSeed.PaidTourInOffer.Id],
            10,
            new DiscountPeriod(today.AddDays(-20), today.AddDays(-15)),
            today.AddDays(-20));

        ExplorersEndedEarlyDiscount = new(
            WellKnownUsers.Explorer,
            [ProductSeed.FreeTourInOffer.Id],
            30,
            new DiscountPeriod(today.AddDays(-2), today.AddDays(3)),
            today.AddDays(-2));
        ExplorersEndedEarlyDiscount.EndEarly(today);

        SecondExplorersScheduledDiscount = new(
            WellKnownUsers.SecondExplorer,
            [ProductSeed.SecondExplorersTourInOffer.Id],
            25,
            new DiscountPeriod(today.AddDays(5), today.AddDays(8)),
            today);

        WalletlessAuthorsActiveDiscountOnOddPrice = new(
            ProductSeed.WalletlessAuthor,
            [ProductSeed.WalletlessAuthorsOddPricedTourInOffer.Id],
            30,
            new DiscountPeriod(today.AddDays(-1), today.AddDays(4)),
            today.AddDays(-1));

        WalletlessAuthorsEndedDiscount = new(
            ProductSeed.WalletlessAuthor,
            [ProductSeed.WalletlessAuthorsTourInOffer.Id],
            40,
            new DiscountPeriod(today.AddDays(-12), today.AddDays(-8)),
            today.AddDays(-12));

        ExplorersEndedDiscountOnTwoTours = new(
            WellKnownUsers.Explorer,
            [ProductSeed.ExplorersLongOfferedTour.Id, ProductSeed.ExplorersTourOfferedFifteenDaysAgo.Id],
            35,
            new DiscountPeriod(today.AddDays(-12), today.AddDays(-9)),
            today.AddDays(-12));

        ExplorersScheduledTieredDiscount = new(
            WellKnownUsers.Explorer,
            [ProductSeed.ExplorersLongOfferedTour.Id],
            new DiscountTiers([new(3, 30), new(10, 20), new(5, 10)], 5),
            new DiscountPeriod(today.AddDays(10), today.AddDays(15)),
            today);

        ExplorersEndedTieredDiscount = new(
            WellKnownUsers.Explorer,
            [ProductSeed.ExplorersLongOfferedTour.Id],
            new DiscountTiers([new(5, 50), new(10, 25)], 0),
            new DiscountPeriod(today.AddDays(-30), today.AddDays(-25)),
            today.AddDays(-30));

        ActiveDiscountOnTourWithGroupPrice = new(
            ProductSeed.GroupPriceAuthor,
            [ProductSeed.DiscountedTourWithGroupPrice.Id],
            20,
            new DiscountPeriod(today.AddDays(-1), today.AddDays(4)),
            today.AddDays(-1));

        ActiveTieredDiscountOnTourWithGroupPrice = new(
            WellKnownUsers.SecondExplorer,
            [ProductSeed.SecondExplorersTourWithGroupPrice.Id],
            new DiscountTiers([new(5, 50)], 10),
            new DiscountPeriod(today.AddDays(-1), today.AddDays(4)),
            today.AddDays(-1));

        ActiveTieredDiscountOnThreeTours = new(
            ProductSeed.TieredDiscountAuthor,
            [ProductSeed.TourWithFreeSeatsInFirstTier.Id, ProductSeed.TourWithFullFirstTier.Id, ProductSeed.TourWithAllTiersFull.Id],
            new DiscountTiers([new(1, 30), new(2, 20)], 10),
            new DiscountPeriod(today.AddDays(-1), today.AddDays(4)),
            today.AddDays(-1));
        ActiveTieredDiscountOnThreeTours.TakeSeat(ProductSeed.TourWithFullFirstTier.Id);
        ActiveTieredDiscountOnThreeTours.TakeSeat(ProductSeed.TourWithAllTiersFull.Id);
        ActiveTieredDiscountOnThreeTours.TakeSeat(ProductSeed.TourWithAllTiersFull.Id);
        ActiveTieredDiscountOnThreeTours.TakeSeat(ProductSeed.TourWithAllTiersFull.Id);
    }

    public static Discount[] All =>
    [
        ExplorersScheduledDiscount,
        ExplorersActiveDiscount,
        ExplorersEndedDiscount,
        ExplorersEndedEarlyDiscount,
        SecondExplorersScheduledDiscount,
        WalletlessAuthorsActiveDiscountOnOddPrice,
        WalletlessAuthorsEndedDiscount,
        ExplorersEndedDiscountOnTwoTours,
        ExplorersScheduledTieredDiscount,
        ExplorersEndedTieredDiscount,
        ActiveDiscountOnTourWithGroupPrice,
        ActiveTieredDiscountOnTourWithGroupPrice,
        ActiveTieredDiscountOnThreeTours
    ];
}

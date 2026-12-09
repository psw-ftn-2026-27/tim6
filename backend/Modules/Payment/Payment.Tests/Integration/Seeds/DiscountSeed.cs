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
    }

    public static Discount[] All =>
    [
        ExplorersScheduledDiscount,
        ExplorersActiveDiscount,
        ExplorersEndedDiscount,
        ExplorersEndedEarlyDiscount,
        SecondExplorersScheduledDiscount
    ];
}

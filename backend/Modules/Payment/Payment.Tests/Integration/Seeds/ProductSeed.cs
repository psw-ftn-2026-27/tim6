using Payment.Domain.Products;
using Shared.Tests;

namespace Payment.Tests.Integration.Seeds;

internal static class ProductSeed
{
    public static readonly Guid WalletlessAuthor = Guid.Parse("40000000-0000-0000-0000-000000000006");
    public static readonly Guid SalesAuthor = Guid.Parse("40000000-0000-0000-0000-000000000008");
    public static readonly Guid GroupPriceAuthor = Guid.Parse("40000000-0000-0000-0000-000000000012");
    public static readonly Guid TieredDiscountAuthor = Guid.Parse("40000000-0000-0000-0000-000000000010");

    private static readonly DateOnly Today = DateOnly.FromDateTime(DateTime.UtcNow);
    private static readonly DateOnly OfferedLongAgo = Today.AddDays(-60);

    public static readonly Product FreeTourInOffer = new(Guid.Parse("30000000-0000-0000-0000-000000000001"), "Šetnja tvrđavom", WellKnownUsers.Explorer, 0, OfferedLongAgo);
    public static readonly Product PaidTourInOffer = new(Guid.Parse("30000000-0000-0000-0000-000000000002"), "Vinogradi Sremskih Karlovaca", WellKnownUsers.Explorer, 300, OfferedLongAgo);
    public static readonly Product WithdrawnTour;
    public static readonly Product ExplorersWithdrawnTour;
    public static readonly Product SecondExplorersTourInOffer = new(Guid.Parse("30000000-0000-0000-0000-000000000008"), "Dunavski kej", WellKnownUsers.SecondExplorer, 200, OfferedLongAgo);
    public static readonly Product WalletlessAuthorsTourInOffer = new(Guid.Parse("30000000-0000-0000-0000-000000000004"), "Fruškogorski manastiri", WalletlessAuthor, 200, OfferedLongAgo);
    public static readonly Product WalletlessAuthorsSecondTourInOffer = new(Guid.Parse("30000000-0000-0000-0000-000000000005"), "Petrovaradinski podzemni hodnici", WalletlessAuthor, 100, OfferedLongAgo);
    public static readonly Product WalletlessAuthorsOddPricedTourInOffer = new(Guid.Parse("30000000-0000-0000-0000-000000000009"), "Zrenjaninski mostovi", WalletlessAuthor, 199, OfferedLongAgo);
    public static readonly Product ExplorersLongOfferedTour = new(Guid.Parse("30000000-0000-0000-0000-000000000010"), "Novosadska katedrala", WellKnownUsers.Explorer, 120, OfferedLongAgo);
    public static readonly Product ExplorersTourOfferedFifteenDaysAgo = new(Guid.Parse("30000000-0000-0000-0000-000000000011"), "Kamenički park", WellKnownUsers.Explorer, 180, Today.AddDays(-15));
    public static readonly Product SalesAuthorsTourSoldWithAndWithoutCoupon = new(Guid.Parse("30000000-0000-0000-0000-00000000000a"), "Novosadske kapije", SalesAuthor, 200, OfferedLongAgo);
    public static readonly Product SalesAuthorsTourSoldAsOftenAsTheCouponTour = new(Guid.Parse("30000000-0000-0000-0000-00000000000b"), "Karađorđev park", SalesAuthor, 100, OfferedLongAgo);
    public static readonly Product SalesAuthorsFreeSoldTour = new(Guid.Parse("30000000-0000-0000-0000-00000000000c"), "Šetnja Dunavom", SalesAuthor, 0, OfferedLongAgo);
    public static readonly Product SalesAuthorsWithdrawnSoldTour;
    public static readonly Product SalesAuthorsWithdrawnUnsoldTour;
    public static readonly Product SalesAuthorsUnsoldTourInOffer = new(Guid.Parse("30000000-0000-0000-0000-00000000000f"), "Begečka jama", SalesAuthor, 90, OfferedLongAgo);
    public static readonly Product DiscountedTourWithGroupPrice;
    public static readonly Product WithdrawnTourWithGroupPrice;
    public static readonly Product SecondExplorersTourWithGroupPrice;
    public static readonly Product TourWithoutGroupPrice = new(Guid.Parse("30000000-0000-0000-0000-000000000015"), "Koviljski rit", GroupPriceAuthor, 160, OfferedLongAgo);
    public static readonly Product WithdrawnTourWithoutGroupPrice;
    public static readonly Product TourWithFreeSeatsInFirstTier = new(Guid.Parse("30000000-0000-0000-0000-000000000012"), "Đerdapska klisura", TieredDiscountAuthor, 200, OfferedLongAgo);
    public static readonly Product TourWithFullFirstTier = new(Guid.Parse("30000000-0000-0000-0000-000000000013"), "Golubačka tvrđava", TieredDiscountAuthor, 100, OfferedLongAgo);
    public static readonly Product TourWithAllTiersFull = new(Guid.Parse("30000000-0000-0000-0000-000000000014"), "Lepenski vir", TieredDiscountAuthor, 300, OfferedLongAgo);

    static ProductSeed()
    {
        WithdrawnTour = new(Guid.Parse("30000000-0000-0000-0000-000000000003"), "Bački salaši", WellKnownUsers.SecondExplorer, 150, OfferedLongAgo);
        WithdrawnTour.WithdrawFromOffer();

        ExplorersWithdrawnTour = new(Guid.Parse("30000000-0000-0000-0000-000000000007"), "Sremski karlovci nocu", WellKnownUsers.Explorer, 250, OfferedLongAgo);
        ExplorersWithdrawnTour.WithdrawFromOffer();

        SalesAuthorsWithdrawnSoldTour = new(Guid.Parse("30000000-0000-0000-0000-00000000000d"), "Stari Slankamen", SalesAuthor, 150);
        SalesAuthorsWithdrawnSoldTour.WithdrawFromOffer();

        SalesAuthorsWithdrawnUnsoldTour = new(Guid.Parse("30000000-0000-0000-0000-00000000000e"), "Titelski breg", SalesAuthor, 120);
        SalesAuthorsWithdrawnUnsoldTour.WithdrawFromOffer();

        DiscountedTourWithGroupPrice = new(Guid.Parse("30000000-0000-0000-0000-000000000017"), "Obedska bara", GroupPriceAuthor, 200, OfferedLongAgo);
        DiscountedTourWithGroupPrice.SetGroupPriceScale(GroupPriceAuthor, new GroupPriceScale([new(3, 10), new(5, 30)]));

        WithdrawnTourWithGroupPrice = new(Guid.Parse("30000000-0000-0000-0000-000000000018"), "Zasavica", GroupPriceAuthor, 140, OfferedLongAgo);
        WithdrawnTourWithGroupPrice.SetGroupPriceScale(GroupPriceAuthor, new GroupPriceScale([new(4, 25)]));
        WithdrawnTourWithGroupPrice.WithdrawFromOffer();

        SecondExplorersTourWithGroupPrice = new(Guid.Parse("30000000-0000-0000-0000-000000000019"), "Carska bara", WellKnownUsers.SecondExplorer, 180, OfferedLongAgo);
        SecondExplorersTourWithGroupPrice.SetGroupPriceScale(WellKnownUsers.SecondExplorer, new GroupPriceScale([new(2, 5)]));

        WithdrawnTourWithoutGroupPrice = new(Guid.Parse("30000000-0000-0000-0000-000000000016"), "Ludaško jezero", GroupPriceAuthor, 110, OfferedLongAgo);
        WithdrawnTourWithoutGroupPrice.WithdrawFromOffer();
    }

    public static Product[] All =>
    [
        FreeTourInOffer,
        PaidTourInOffer,
        WithdrawnTour,
        WalletlessAuthorsTourInOffer,
        WalletlessAuthorsSecondTourInOffer,
        ExplorersWithdrawnTour,
        SecondExplorersTourInOffer,
        WalletlessAuthorsOddPricedTourInOffer,
        ExplorersLongOfferedTour,
        ExplorersTourOfferedFifteenDaysAgo,
        SalesAuthorsTourSoldWithAndWithoutCoupon,
        SalesAuthorsTourSoldAsOftenAsTheCouponTour,
        SalesAuthorsFreeSoldTour,
        SalesAuthorsWithdrawnSoldTour,
        SalesAuthorsWithdrawnUnsoldTour,
        SalesAuthorsUnsoldTourInOffer,
        DiscountedTourWithGroupPrice,
        WithdrawnTourWithGroupPrice,
        SecondExplorersTourWithGroupPrice,
        TourWithoutGroupPrice,
        WithdrawnTourWithoutGroupPrice,
        TourWithFreeSeatsInFirstTier,
        TourWithFullFirstTier,
        TourWithAllTiersFull
    ];
}

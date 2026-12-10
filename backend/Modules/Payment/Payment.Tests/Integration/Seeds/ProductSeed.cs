using Payment.Domain.Products;
using Shared.Tests;

namespace Payment.Tests.Integration.Seeds;

internal static class ProductSeed
{
    public static readonly Guid WalletlessAuthor = Guid.Parse("40000000-0000-0000-0000-000000000006");
    public static readonly Guid SalesAuthor = Guid.Parse("40000000-0000-0000-0000-000000000008");

    public static readonly Product FreeTourInOffer = new(Guid.Parse("30000000-0000-0000-0000-000000000001"), "Šetnja tvrđavom", WellKnownUsers.Explorer, 0);
    public static readonly Product PaidTourInOffer = new(Guid.Parse("30000000-0000-0000-0000-000000000002"), "Vinogradi Sremskih Karlovaca", WellKnownUsers.Explorer, 300);
    public static readonly Product WithdrawnTour;
    public static readonly Product ExplorersWithdrawnTour;
    public static readonly Product SecondExplorersTourInOffer = new(Guid.Parse("30000000-0000-0000-0000-000000000008"), "Dunavski kej", WellKnownUsers.SecondExplorer, 200);
    public static readonly Product WalletlessAuthorsTourInOffer = new(Guid.Parse("30000000-0000-0000-0000-000000000004"), "Fruškogorski manastiri", WalletlessAuthor, 200);
    public static readonly Product WalletlessAuthorsSecondTourInOffer = new(Guid.Parse("30000000-0000-0000-0000-000000000005"), "Petrovaradinski podzemni hodnici", WalletlessAuthor, 100);
    public static readonly Product WalletlessAuthorsOddPricedTourInOffer = new(Guid.Parse("30000000-0000-0000-0000-000000000009"), "Zrenjaninski mostovi", WalletlessAuthor, 199);
    public static readonly Product SalesAuthorsTourSoldWithAndWithoutCoupon = new(Guid.Parse("30000000-0000-0000-0000-00000000000a"), "Novosadske kapije", SalesAuthor, 200);
    public static readonly Product SalesAuthorsTourSoldAsOftenAsTheCouponTour = new(Guid.Parse("30000000-0000-0000-0000-00000000000b"), "Karađorđev park", SalesAuthor, 100);
    public static readonly Product SalesAuthorsFreeSoldTour = new(Guid.Parse("30000000-0000-0000-0000-00000000000c"), "Šetnja Dunavom", SalesAuthor, 0);
    public static readonly Product SalesAuthorsWithdrawnSoldTour;
    public static readonly Product SalesAuthorsWithdrawnUnsoldTour;
    public static readonly Product SalesAuthorsUnsoldTourInOffer = new(Guid.Parse("30000000-0000-0000-0000-00000000000f"), "Begečka jama", SalesAuthor, 90);

    static ProductSeed()
    {
        WithdrawnTour = new(Guid.Parse("30000000-0000-0000-0000-000000000003"), "Bački salaši", WellKnownUsers.SecondExplorer, 150);
        WithdrawnTour.WithdrawFromOffer();

        ExplorersWithdrawnTour = new(Guid.Parse("30000000-0000-0000-0000-000000000007"), "Sremski karlovci nocu", WellKnownUsers.Explorer, 250);
        ExplorersWithdrawnTour.WithdrawFromOffer();

        SalesAuthorsWithdrawnSoldTour = new(Guid.Parse("30000000-0000-0000-0000-00000000000d"), "Stari Slankamen", SalesAuthor, 150);
        SalesAuthorsWithdrawnSoldTour.WithdrawFromOffer();

        SalesAuthorsWithdrawnUnsoldTour = new(Guid.Parse("30000000-0000-0000-0000-00000000000e"), "Titelski breg", SalesAuthor, 120);
        SalesAuthorsWithdrawnUnsoldTour.WithdrawFromOffer();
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
        SalesAuthorsTourSoldWithAndWithoutCoupon,
        SalesAuthorsTourSoldAsOftenAsTheCouponTour,
        SalesAuthorsFreeSoldTour,
        SalesAuthorsWithdrawnSoldTour,
        SalesAuthorsWithdrawnUnsoldTour,
        SalesAuthorsUnsoldTourInOffer
    ];
}

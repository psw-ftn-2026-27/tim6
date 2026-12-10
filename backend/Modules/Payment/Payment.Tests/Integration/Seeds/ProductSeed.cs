using Payment.Domain.Products;
using Shared.Tests;

namespace Payment.Tests.Integration.Seeds;

internal static class ProductSeed
{
    public static readonly Guid WalletlessAuthor = Guid.Parse("40000000-0000-0000-0000-000000000006");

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

    static ProductSeed()
    {
        WithdrawnTour = new(Guid.Parse("30000000-0000-0000-0000-000000000003"), "Bački salaši", WellKnownUsers.SecondExplorer, 150, OfferedLongAgo);
        WithdrawnTour.WithdrawFromOffer();

        ExplorersWithdrawnTour = new(Guid.Parse("30000000-0000-0000-0000-000000000007"), "Sremski karlovci nocu", WellKnownUsers.Explorer, 250, OfferedLongAgo);
        ExplorersWithdrawnTour.WithdrawFromOffer();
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
        ExplorersTourOfferedFifteenDaysAgo
    ];
}

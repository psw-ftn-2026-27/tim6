using Payment.Domain.Products;
using Shared.Tests;

namespace Payment.Tests.Integration.Seeds;

internal static class ProductSeed
{
    public static readonly Product FreeTourInOffer = new(Guid.Parse("30000000-0000-0000-0000-000000000001"), "Šetnja tvrđavom", WellKnownUsers.Explorer, 0);
    public static readonly Product PaidTourInOffer = new(Guid.Parse("30000000-0000-0000-0000-000000000002"), "Vinogradi Sremskih Karlovaca", WellKnownUsers.Explorer, 300);
    public static readonly Product WithdrawnTour;
    public static readonly Product ExplorersWithdrawnTour;
    public static readonly Product SecondExplorersTourInOffer = new(Guid.Parse("30000000-0000-0000-0000-000000000005"), "Fruškogorski manastiri", WellKnownUsers.SecondExplorer, 200);

    static ProductSeed()
    {
        WithdrawnTour = new(Guid.Parse("30000000-0000-0000-0000-000000000003"), "Bački salaši", WellKnownUsers.SecondExplorer, 150);
        WithdrawnTour.WithdrawFromOffer();

        ExplorersWithdrawnTour = new(Guid.Parse("30000000-0000-0000-0000-000000000004"), "Petrovaradinski podzemni hodnici", WellKnownUsers.Explorer, 250);
        ExplorersWithdrawnTour.WithdrawFromOffer();
    }

    public static Product[] All => [FreeTourInOffer, PaidTourInOffer, WithdrawnTour, ExplorersWithdrawnTour, SecondExplorersTourInOffer];
}

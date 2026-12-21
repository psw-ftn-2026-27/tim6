using Payment.Domain.PurchaseTokens;
using Shared.Tests;

namespace Social.Tests.Integration.Seeds;

internal static class PurchaseTokenSeed
{
    private static readonly DateTime PurchaseTime = new(2026, 11, 1, 10, 0, 0, DateTimeKind.Utc);

    public static readonly PurchaseToken ExplorersMonasteries = new(WellKnownUsers.Explorer, TourSeed.PublishedMonasteries.Id, TourSeed.PublishedMonasteries.Name, PurchaseTime, TourSeed.PublishedMonasteries.AuthorId, 0);
    public static readonly PurchaseToken ExplorersVineyards = new(WellKnownUsers.Explorer, TourSeed.PublishedVineyards.Id, TourSeed.PublishedVineyards.Name, PurchaseTime, TourSeed.PublishedVineyards.AuthorId, 0);
    public static readonly PurchaseToken ExplorersSalashes = new(WellKnownUsers.Explorer, TourSeed.PublishedSalashes.Id, TourSeed.PublishedSalashes.Name, PurchaseTime, TourSeed.PublishedSalashes.AuthorId, 0);
    public static readonly PurchaseToken ExplorersForestTrail = new(WellKnownUsers.Explorer, TourSeed.PublishedForestTrail.Id, TourSeed.PublishedForestTrail.Name, PurchaseTime, TourSeed.PublishedForestTrail.AuthorId, 0);
    public static readonly PurchaseToken SecondExplorersVineyards = new(WellKnownUsers.SecondExplorer, TourSeed.PublishedVineyards.Id, TourSeed.PublishedVineyards.Name, PurchaseTime, TourSeed.PublishedVineyards.AuthorId, 0);

    public static PurchaseToken[] All => [ExplorersMonasteries, ExplorersVineyards, ExplorersSalashes, ExplorersForestTrail, SecondExplorersVineyards];
}

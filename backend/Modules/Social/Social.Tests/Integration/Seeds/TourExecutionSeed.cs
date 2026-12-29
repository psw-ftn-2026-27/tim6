using Exploration.Domain.TourExecutions;
using Exploration.Domain.Tours;
using Shared.Tests;

namespace Social.Tests.Integration.Seeds;

internal static class TourExecutionSeed
{
    public static readonly TourExecution ExplorersCompletedMonasteries;
    public static readonly TourExecution ExplorersCompletedVineyards;
    public static readonly TourExecution ExplorersCompletedSalashes;
    public static readonly TourExecution ExplorersCompletedPalic;
    public static readonly TourExecution SecondExplorersCompletedVineyards;
    public static readonly TourExecution ThirdDemoExplorersCompletedForestTrail;
    public static readonly TourExecution ThirdDemoExplorersCompletedRiverIslands;
    public static readonly TourExecution ThirdDemoExplorersCompletedOldCrafts;
    public static readonly TourExecution ThirdDemoExplorersCompletedStreetArt;
    public static readonly TourExecution ThirdDemoExplorersCompletedNightSky;
    public static readonly TourExecution SecondDemoExplorersCompletedForestTrail;
    public static readonly TourExecution FourthExplorersStartedForestTrail;

    static TourExecutionSeed()
    {
        ExplorersCompletedMonasteries = new(WellKnownUsers.Explorer, TourSeed.PublishedMonasteries.Id, new Location(45.1200, 19.9400));
        ExplorersCompletedMonasteries.CompleteKeyPoint(TourSeed.PublishedMonasteries.KeyPoints[0].Id, TourSeed.PublishedMonasteries.KeyPoints.Count);
        ExplorersCompletedMonasteries.CompleteKeyPoint(TourSeed.PublishedMonasteries.KeyPoints[1].Id, TourSeed.PublishedMonasteries.KeyPoints.Count);
        ExplorersCompletedMonasteries.Complete();

        ExplorersCompletedVineyards = new(WellKnownUsers.Explorer, TourSeed.PublishedVineyards.Id, new Location(45.2050, 19.9350));
        ExplorersCompletedVineyards.CompleteKeyPoint(TourSeed.PublishedVineyards.KeyPoints[0].Id, TourSeed.PublishedVineyards.KeyPoints.Count);
        ExplorersCompletedVineyards.CompleteKeyPoint(TourSeed.PublishedVineyards.KeyPoints[1].Id, TourSeed.PublishedVineyards.KeyPoints.Count);
        ExplorersCompletedVineyards.Complete();

        ExplorersCompletedSalashes = new(WellKnownUsers.Explorer, TourSeed.PublishedSalashes.Id, new Location(45.2950, 19.7800));
        ExplorersCompletedSalashes.CompleteKeyPoint(TourSeed.PublishedSalashes.KeyPoints[0].Id, TourSeed.PublishedSalashes.KeyPoints.Count);
        ExplorersCompletedSalashes.CompleteKeyPoint(TourSeed.PublishedSalashes.KeyPoints[1].Id, TourSeed.PublishedSalashes.KeyPoints.Count);
        ExplorersCompletedSalashes.Complete();

        ExplorersCompletedPalic = new(WellKnownUsers.Explorer, TourSeed.PublishedPalic.Id, new Location(46.0990, 19.7600));
        ExplorersCompletedPalic.CompleteKeyPoint(TourSeed.PublishedPalic.KeyPoints[0].Id, TourSeed.PublishedPalic.KeyPoints.Count);
        ExplorersCompletedPalic.CompleteKeyPoint(TourSeed.PublishedPalic.KeyPoints[1].Id, TourSeed.PublishedPalic.KeyPoints.Count);
        ExplorersCompletedPalic.Complete();

        SecondExplorersCompletedVineyards = new(WellKnownUsers.SecondExplorer, TourSeed.PublishedVineyards.Id, new Location(45.2050, 19.9350));
        SecondExplorersCompletedVineyards.CompleteKeyPoint(TourSeed.PublishedVineyards.KeyPoints[0].Id, TourSeed.PublishedVineyards.KeyPoints.Count);
        SecondExplorersCompletedVineyards.CompleteKeyPoint(TourSeed.PublishedVineyards.KeyPoints[1].Id, TourSeed.PublishedVineyards.KeyPoints.Count);
        SecondExplorersCompletedVineyards.Complete();

        ThirdDemoExplorersCompletedForestTrail = new(FollowSeed.ThirdDemoExplorer, TourSeed.PublishedForestTrail.Id, new Location(45.1660, 19.9030));
        ThirdDemoExplorersCompletedForestTrail.CompleteKeyPoint(TourSeed.PublishedForestTrail.KeyPoints[0].Id, TourSeed.PublishedForestTrail.KeyPoints.Count);
        ThirdDemoExplorersCompletedForestTrail.CompleteKeyPoint(TourSeed.PublishedForestTrail.KeyPoints[1].Id, TourSeed.PublishedForestTrail.KeyPoints.Count);
        ThirdDemoExplorersCompletedForestTrail.Complete();

        ThirdDemoExplorersCompletedRiverIslands = new(FollowSeed.ThirdDemoExplorer, TourSeed.PublishedRiverIslands.Id, new Location(45.2300, 19.8400));
        ThirdDemoExplorersCompletedRiverIslands.CompleteKeyPoint(TourSeed.PublishedRiverIslands.KeyPoints[0].Id, TourSeed.PublishedRiverIslands.KeyPoints.Count);
        ThirdDemoExplorersCompletedRiverIslands.CompleteKeyPoint(TourSeed.PublishedRiverIslands.KeyPoints[1].Id, TourSeed.PublishedRiverIslands.KeyPoints.Count);
        ThirdDemoExplorersCompletedRiverIslands.Complete();

        ThirdDemoExplorersCompletedOldCrafts = new(FollowSeed.ThirdDemoExplorer, TourSeed.PublishedOldCrafts.Id, new Location(45.2550, 19.8450));
        ThirdDemoExplorersCompletedOldCrafts.CompleteKeyPoint(TourSeed.PublishedOldCrafts.KeyPoints[0].Id, TourSeed.PublishedOldCrafts.KeyPoints.Count);
        ThirdDemoExplorersCompletedOldCrafts.CompleteKeyPoint(TourSeed.PublishedOldCrafts.KeyPoints[1].Id, TourSeed.PublishedOldCrafts.KeyPoints.Count);
        ThirdDemoExplorersCompletedOldCrafts.Complete();

        // The clock is read on completion, so the pause keeps the order of the completions strict.
        Thread.Sleep(5);
        ThirdDemoExplorersCompletedStreetArt = new(FollowSeed.ThirdDemoExplorer, TourSeed.PublishedStreetArt.Id, new Location(45.2500, 19.8300));
        ThirdDemoExplorersCompletedStreetArt.CompleteKeyPoint(TourSeed.PublishedStreetArt.KeyPoints[0].Id, TourSeed.PublishedStreetArt.KeyPoints.Count);
        ThirdDemoExplorersCompletedStreetArt.CompleteKeyPoint(TourSeed.PublishedStreetArt.KeyPoints[1].Id, TourSeed.PublishedStreetArt.KeyPoints.Count);
        ThirdDemoExplorersCompletedStreetArt.Complete();

        Thread.Sleep(5);
        ThirdDemoExplorersCompletedNightSky = new(FollowSeed.ThirdDemoExplorer, TourSeed.PublishedNightSky.Id, new Location(45.1500, 19.8500));
        ThirdDemoExplorersCompletedNightSky.CompleteKeyPoint(TourSeed.PublishedNightSky.KeyPoints[0].Id, TourSeed.PublishedNightSky.KeyPoints.Count);
        ThirdDemoExplorersCompletedNightSky.CompleteKeyPoint(TourSeed.PublishedNightSky.KeyPoints[1].Id, TourSeed.PublishedNightSky.KeyPoints.Count);
        ThirdDemoExplorersCompletedNightSky.Complete();

        SecondDemoExplorersCompletedForestTrail = new(FollowSeed.SecondDemoExplorer, TourSeed.PublishedForestTrail.Id, new Location(45.1660, 19.9030));
        SecondDemoExplorersCompletedForestTrail.CompleteKeyPoint(TourSeed.PublishedForestTrail.KeyPoints[0].Id, TourSeed.PublishedForestTrail.KeyPoints.Count);
        SecondDemoExplorersCompletedForestTrail.CompleteKeyPoint(TourSeed.PublishedForestTrail.KeyPoints[1].Id, TourSeed.PublishedForestTrail.KeyPoints.Count);
        SecondDemoExplorersCompletedForestTrail.Complete();

        FourthExplorersStartedForestTrail = new(FollowSeed.FourthExplorer, TourSeed.PublishedForestTrail.Id, new Location(45.1660, 19.9030));
    }

    public static TourExecution[] All => [ExplorersCompletedMonasteries, ExplorersCompletedVineyards, ExplorersCompletedSalashes, ExplorersCompletedPalic, SecondExplorersCompletedVineyards,
        ThirdDemoExplorersCompletedForestTrail, ThirdDemoExplorersCompletedRiverIslands, ThirdDemoExplorersCompletedOldCrafts, ThirdDemoExplorersCompletedStreetArt, ThirdDemoExplorersCompletedNightSky,
        SecondDemoExplorersCompletedForestTrail, FourthExplorersStartedForestTrail];
}

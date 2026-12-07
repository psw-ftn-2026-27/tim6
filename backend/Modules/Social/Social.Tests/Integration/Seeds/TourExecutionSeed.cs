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

    static TourExecutionSeed()
    {
        ExplorersCompletedMonasteries = new(WellKnownUsers.Explorer, TourSeed.PublishedMonasteries.Id, new Location(45.1200, 19.9400));
        ExplorersCompletedMonasteries.CompleteKeyPoint(TourSeed.PublishedMonasteries.KeyPoints[0].Id);
        ExplorersCompletedMonasteries.CompleteKeyPoint(TourSeed.PublishedMonasteries.KeyPoints[1].Id);
        ExplorersCompletedMonasteries.Complete();

        ExplorersCompletedVineyards = new(WellKnownUsers.Explorer, TourSeed.PublishedVineyards.Id, new Location(45.2050, 19.9350));
        ExplorersCompletedVineyards.CompleteKeyPoint(TourSeed.PublishedVineyards.KeyPoints[0].Id);
        ExplorersCompletedVineyards.CompleteKeyPoint(TourSeed.PublishedVineyards.KeyPoints[1].Id);
        ExplorersCompletedVineyards.Complete();

        ExplorersCompletedSalashes = new(WellKnownUsers.Explorer, TourSeed.PublishedSalashes.Id, new Location(45.2950, 19.7800));
        ExplorersCompletedSalashes.CompleteKeyPoint(TourSeed.PublishedSalashes.KeyPoints[0].Id);
        ExplorersCompletedSalashes.CompleteKeyPoint(TourSeed.PublishedSalashes.KeyPoints[1].Id);
        ExplorersCompletedSalashes.Complete();

        ExplorersCompletedPalic = new(WellKnownUsers.Explorer, TourSeed.PublishedPalic.Id, new Location(46.0990, 19.7600));
        ExplorersCompletedPalic.CompleteKeyPoint(TourSeed.PublishedPalic.KeyPoints[0].Id);
        ExplorersCompletedPalic.CompleteKeyPoint(TourSeed.PublishedPalic.KeyPoints[1].Id);
        ExplorersCompletedPalic.Complete();

        SecondExplorersCompletedVineyards = new(WellKnownUsers.SecondExplorer, TourSeed.PublishedVineyards.Id, new Location(45.2050, 19.9350));
        SecondExplorersCompletedVineyards.CompleteKeyPoint(TourSeed.PublishedVineyards.KeyPoints[0].Id);
        SecondExplorersCompletedVineyards.CompleteKeyPoint(TourSeed.PublishedVineyards.KeyPoints[1].Id);
        SecondExplorersCompletedVineyards.Complete();
    }

    public static TourExecution[] All => [ExplorersCompletedMonasteries, ExplorersCompletedVineyards, ExplorersCompletedSalashes, ExplorersCompletedPalic, SecondExplorersCompletedVineyards];
}

using Exploration.Domain.TourExecutions;
using Exploration.Domain.Tours;
using Shared.Tests;

namespace Exploration.Tests.Integration.Seeds;

internal static class TourExecutionSeed
{
    /// <summary>
    /// A fourth user only this module's tests know. <see cref="WellKnownUsers"/> is platform-owned and has
    /// three users, and each of them already plays a role here: Explorer has an active session, and
    /// SecondExplorer must have none so the start tests can start one. Feature modules store users as plain
    /// IDs, so this one needs no identity record.
    /// </summary>
    public static readonly Guid ThirdExplorer = Guid.Parse("00000000-0000-0000-0000-000000000004");

    /// <summary>
    /// Module-local users for sharing completed tours with other modules. Each one holds a single combination
    /// of executions, so the sharing tests do not depend on the executions the other tests change.
    /// </summary>
    public static readonly Guid ExplorerWithCompletedAbandonedAndActiveExecutions = Guid.Parse("00000000-0000-0000-0000-000000000005");
    public static readonly Guid ExplorerWhoCompletedATourTwice = Guid.Parse("00000000-0000-0000-0000-000000000006");
    public static readonly Guid ExplorerWhoCompletedAnArchivedTour = Guid.Parse("00000000-0000-0000-0000-000000000007");
    public static readonly Guid ExplorerWhoCompletedTheForestTrail = Guid.Parse("00000000-0000-0000-0000-000000000008");

    public static readonly Guid ExplorerWhoAbandonedATourAfterCompletingIt = Guid.Parse("00000000-0000-0000-0000-000000000009");

    public static readonly TourExecution ExplorersActiveVineyards = new(WellKnownUsers.Explorer, TourSeed.PublishedVineyards.Id, new Location(45.2050, 19.9350));
    public static readonly TourExecution SecondExplorersAbandonedVineyards;
    public static readonly TourExecution ExplorersAbandonedFortressUndergroundAfterTheFirstKeyPoint;
    public static readonly TourExecution ThirdExplorersActiveFortressUndergroundAfterTwoKeyPoints;
    public static readonly TourExecution SecondExplorersCompletedMonasteries;
    public static readonly TourExecution MixedExplorersCompletedMonasteries;
    public static readonly TourExecution MixedExplorersAbandonedForestTrailAfterTheFirstKeyPoint;
    public static readonly TourExecution MixedExplorersActivePalic;
    public static readonly TourExecution RepeatingExplorersFirstCompletedMonasteries;
    public static readonly TourExecution RepeatingExplorersSecondCompletedMonasteries;
    public static readonly TourExecution ArchivedTourExplorersCompletedSalashes;
    public static readonly TourExecution ForestExplorersCompletedForestTrail;
    public static readonly TourExecution ForestExplorersCompletedPalic;
    public static readonly TourExecution ReturningExplorersCompletedMonasteries;
    public static readonly TourExecution ReturningExplorersLaterAbandonedMonasteries;

    static TourExecutionSeed()
    {
        ReturningExplorersCompletedMonasteries = new(ExplorerWhoAbandonedATourAfterCompletingIt, TourSeed.PublishedMonasteries.Id, new Location(45.1200, 19.9400));
        ReturningExplorersCompletedMonasteries.CompleteKeyPoint(TourSeed.PublishedMonasteries.KeyPoints[0].Id, TourSeed.PublishedMonasteries.KeyPoints.Count);
        ReturningExplorersCompletedMonasteries.CompleteKeyPoint(TourSeed.PublishedMonasteries.KeyPoints[1].Id, TourSeed.PublishedMonasteries.KeyPoints.Count);
        ReturningExplorersCompletedMonasteries.Complete();

        SecondExplorersAbandonedVineyards = new(WellKnownUsers.SecondExplorer, TourSeed.PublishedVineyards.Id, new Location(45.2040, 19.9340));
        SecondExplorersAbandonedVineyards.Abandon();

        ExplorersAbandonedFortressUndergroundAfterTheFirstKeyPoint = new(WellKnownUsers.Explorer, TourSeed.PublishedFortressUndergroundWithPreview.Id, new Location(45.2530, 19.8620));
        ExplorersAbandonedFortressUndergroundAfterTheFirstKeyPoint.CompleteKeyPoint(TourSeed.PublishedFortressUndergroundWithPreview.KeyPoints[0].Id, TourSeed.PublishedFortressUndergroundWithPreview.KeyPoints.Count);
        ExplorersAbandonedFortressUndergroundAfterTheFirstKeyPoint.Abandon();

        ThirdExplorersActiveFortressUndergroundAfterTwoKeyPoints = new(ThirdExplorer, TourSeed.PublishedFortressUndergroundWithPreview.Id, new Location(45.2530, 19.8620));
        ThirdExplorersActiveFortressUndergroundAfterTwoKeyPoints.CompleteKeyPoint(TourSeed.PublishedFortressUndergroundWithPreview.KeyPoints[0].Id, TourSeed.PublishedFortressUndergroundWithPreview.KeyPoints.Count);
        ThirdExplorersActiveFortressUndergroundAfterTwoKeyPoints.CompleteKeyPoint(TourSeed.PublishedFortressUndergroundWithPreview.KeyPoints[1].Id, TourSeed.PublishedFortressUndergroundWithPreview.KeyPoints.Count);

        SecondExplorersCompletedMonasteries = new(WellKnownUsers.SecondExplorer, TourSeed.PublishedMonasteries.Id, new Location(45.1200, 19.9400));
        SecondExplorersCompletedMonasteries.CompleteKeyPoint(TourSeed.PublishedMonasteries.KeyPoints[0].Id, TourSeed.PublishedMonasteries.KeyPoints.Count);
        SecondExplorersCompletedMonasteries.CompleteKeyPoint(TourSeed.PublishedMonasteries.KeyPoints[1].Id, TourSeed.PublishedMonasteries.KeyPoints.Count);
        SecondExplorersCompletedMonasteries.Complete();

        MixedExplorersCompletedMonasteries = new(ExplorerWithCompletedAbandonedAndActiveExecutions, TourSeed.PublishedMonasteries.Id, new Location(45.1200, 19.9400));
        MixedExplorersCompletedMonasteries.CompleteKeyPoint(TourSeed.PublishedMonasteries.KeyPoints[0].Id, TourSeed.PublishedMonasteries.KeyPoints.Count);
        MixedExplorersCompletedMonasteries.CompleteKeyPoint(TourSeed.PublishedMonasteries.KeyPoints[1].Id, TourSeed.PublishedMonasteries.KeyPoints.Count);
        MixedExplorersCompletedMonasteries.Complete();

        MixedExplorersAbandonedForestTrailAfterTheFirstKeyPoint = new(ExplorerWithCompletedAbandonedAndActiveExecutions, TourSeed.PublishedForestTrailWithUntrimmedTag.Id, new Location(45.1660, 19.9030));
        MixedExplorersAbandonedForestTrailAfterTheFirstKeyPoint.CompleteKeyPoint(TourSeed.PublishedForestTrailWithUntrimmedTag.KeyPoints[0].Id, TourSeed.PublishedForestTrailWithUntrimmedTag.KeyPoints.Count);
        MixedExplorersAbandonedForestTrailAfterTheFirstKeyPoint.Abandon();

        MixedExplorersActivePalic = new(ExplorerWithCompletedAbandonedAndActiveExecutions, TourSeed.PublishedPalicWithoutPreview.Id, new Location(46.0990, 19.7600));

        RepeatingExplorersFirstCompletedMonasteries = new(ExplorerWhoCompletedATourTwice, TourSeed.PublishedMonasteries.Id, new Location(45.1200, 19.9400));
        RepeatingExplorersFirstCompletedMonasteries.CompleteKeyPoint(TourSeed.PublishedMonasteries.KeyPoints[0].Id, TourSeed.PublishedMonasteries.KeyPoints.Count);
        RepeatingExplorersFirstCompletedMonasteries.CompleteKeyPoint(TourSeed.PublishedMonasteries.KeyPoints[1].Id, TourSeed.PublishedMonasteries.KeyPoints.Count);
        RepeatingExplorersFirstCompletedMonasteries.Complete();

        RepeatingExplorersSecondCompletedMonasteries = new(ExplorerWhoCompletedATourTwice, TourSeed.PublishedMonasteries.Id, new Location(45.1200, 19.9400));
        RepeatingExplorersSecondCompletedMonasteries.CompleteKeyPoint(TourSeed.PublishedMonasteries.KeyPoints[0].Id, TourSeed.PublishedMonasteries.KeyPoints.Count);
        RepeatingExplorersSecondCompletedMonasteries.CompleteKeyPoint(TourSeed.PublishedMonasteries.KeyPoints[1].Id, TourSeed.PublishedMonasteries.KeyPoints.Count);
        RepeatingExplorersSecondCompletedMonasteries.Complete();

        ArchivedTourExplorersCompletedSalashes = new(ExplorerWhoCompletedAnArchivedTour, TourSeed.ArchivedSalashes.Id, new Location(45.2950, 19.7800));
        ArchivedTourExplorersCompletedSalashes.CompleteKeyPoint(TourSeed.ArchivedSalashes.KeyPoints[0].Id, TourSeed.ArchivedSalashes.KeyPoints.Count);
        ArchivedTourExplorersCompletedSalashes.CompleteKeyPoint(TourSeed.ArchivedSalashes.KeyPoints[1].Id, TourSeed.ArchivedSalashes.KeyPoints.Count);
        ArchivedTourExplorersCompletedSalashes.Complete();

        ForestExplorersCompletedForestTrail = new(ExplorerWhoCompletedTheForestTrail, TourSeed.PublishedForestTrailWithUntrimmedTag.Id, new Location(45.1660, 19.9030));
        ForestExplorersCompletedForestTrail.CompleteKeyPoint(TourSeed.PublishedForestTrailWithUntrimmedTag.KeyPoints[0].Id, TourSeed.PublishedForestTrailWithUntrimmedTag.KeyPoints.Count);
        ForestExplorersCompletedForestTrail.CompleteKeyPoint(TourSeed.PublishedForestTrailWithUntrimmedTag.KeyPoints[1].Id, TourSeed.PublishedForestTrailWithUntrimmedTag.KeyPoints.Count);
        ForestExplorersCompletedForestTrail.Complete();

        ForestExplorersCompletedPalic = new(ExplorerWhoCompletedTheForestTrail, TourSeed.PublishedPalicWithoutPreview.Id, new Location(46.0990, 19.7600));
        ForestExplorersCompletedPalic.CompleteKeyPoint(TourSeed.PublishedPalicWithoutPreview.KeyPoints[0].Id, TourSeed.PublishedPalicWithoutPreview.KeyPoints.Count);
        ForestExplorersCompletedPalic.CompleteKeyPoint(TourSeed.PublishedPalicWithoutPreview.KeyPoints[1].Id, TourSeed.PublishedPalicWithoutPreview.KeyPoints.Count);
        ForestExplorersCompletedPalic.Complete();

        ReturningExplorersLaterAbandonedMonasteries = new(ExplorerWhoAbandonedATourAfterCompletingIt, TourSeed.PublishedMonasteries.Id, new Location(45.1200, 19.9400));
        ReturningExplorersLaterAbandonedMonasteries.Abandon();
    }

    public static TourExecution[] All => [ExplorersActiveVineyards, SecondExplorersAbandonedVineyards, ExplorersAbandonedFortressUndergroundAfterTheFirstKeyPoint, ThirdExplorersActiveFortressUndergroundAfterTwoKeyPoints, SecondExplorersCompletedMonasteries, MixedExplorersCompletedMonasteries, MixedExplorersAbandonedForestTrailAfterTheFirstKeyPoint, MixedExplorersActivePalic, RepeatingExplorersFirstCompletedMonasteries, RepeatingExplorersSecondCompletedMonasteries, ArchivedTourExplorersCompletedSalashes, ForestExplorersCompletedForestTrail, ForestExplorersCompletedPalic, ReturningExplorersCompletedMonasteries, ReturningExplorersLaterAbandonedMonasteries];
}

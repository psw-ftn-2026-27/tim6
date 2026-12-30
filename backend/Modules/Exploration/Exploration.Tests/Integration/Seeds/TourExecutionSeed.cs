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

    /// <summary>
    /// Module-local users for resuming an abandoned tour. Each one holds a single situation, and none of them
    /// has another active tour that would stop them from resuming.
    /// </summary>
    public static readonly Guid ExplorerWhoCanResumeATour = Guid.Parse("00000000-0000-0000-0000-000000000010");
    public static readonly Guid ExplorerWhoIsTooLateToResumeATour = Guid.Parse("00000000-0000-0000-0000-000000000011");
    public static readonly Guid ExplorerWhoResumedATour = Guid.Parse("00000000-0000-0000-0000-000000000012");
    public static readonly Guid ExplorerWhoStartedATourOver = Guid.Parse("00000000-0000-0000-0000-000000000013");

    /// <summary>
    /// A module-local user for the overview of own executions, with one execution of each status. The completed one
    /// lasts about two hours. The three are created far apart in the static constructor, so that each has its own
    /// start time.
    /// </summary>
    public static readonly Guid ExplorerWithAnExecutionOfEachStatus = Guid.Parse("00000000-0000-0000-0000-000000000014");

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
    public static readonly TourExecution ResumableFortressUndergroundAfterTheFirstKeyPoint;
    public static readonly TourExecution ExpiredFortressUndergroundAfterTheFirstKeyPoint;
    public static readonly TourExecution ResumedFortressUnderground;
    public static readonly TourExecution StartedOverExplorersAbandonedFortressUndergroundAfterTheFirstKeyPoint;
    public static readonly TourExecution StartedOverExplorersActiveFortressUnderground;
    public static readonly TourExecution OverviewExplorersMonasteriesCompletedInTwoHours;
    public static readonly TourExecution OverviewExplorersAbandonedForestTrailAfterTheFirstKeyPoint;
    public static readonly TourExecution OverviewExplorersActivePalic;

    static TourExecutionSeed()
    {
        // Resuming at a past moment is the only way to give a completed execution a duration.
        OverviewExplorersMonasteriesCompletedInTwoHours = new(ExplorerWithAnExecutionOfEachStatus, TourSeed.PublishedMonasteries.Id, new Location(45.1200, 19.9400));
        OverviewExplorersMonasteriesCompletedInTwoHours.CompleteKeyPoint(TourSeed.PublishedMonasteries.KeyPoints[0].Id, TourSeed.PublishedMonasteries.KeyPoints.Count);
        OverviewExplorersMonasteriesCompletedInTwoHours.Abandon();
        OverviewExplorersMonasteriesCompletedInTwoHours.Resume(DateTime.UtcNow.AddHours(-2), true);
        OverviewExplorersMonasteriesCompletedInTwoHours.CompleteKeyPoint(TourSeed.PublishedMonasteries.KeyPoints[1].Id, TourSeed.PublishedMonasteries.KeyPoints.Count);
        OverviewExplorersMonasteriesCompletedInTwoHours.Complete();

        StartedOverExplorersAbandonedFortressUndergroundAfterTheFirstKeyPoint = new(ExplorerWhoStartedATourOver, TourSeed.PublishedFortressUndergroundWithPreview.Id, new Location(45.2530, 19.8620));
        StartedOverExplorersAbandonedFortressUndergroundAfterTheFirstKeyPoint.CompleteKeyPoint(TourSeed.PublishedFortressUndergroundWithPreview.KeyPoints[0].Id, TourSeed.PublishedFortressUndergroundWithPreview.KeyPoints.Count);
        StartedOverExplorersAbandonedFortressUndergroundAfterTheFirstKeyPoint.Abandon();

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

        OverviewExplorersAbandonedForestTrailAfterTheFirstKeyPoint = new(ExplorerWithAnExecutionOfEachStatus, TourSeed.PublishedForestTrailWithUntrimmedTag.Id, new Location(45.1660, 19.9030));
        OverviewExplorersAbandonedForestTrailAfterTheFirstKeyPoint.CompleteKeyPoint(TourSeed.PublishedForestTrailWithUntrimmedTag.KeyPoints[0].Id, TourSeed.PublishedForestTrailWithUntrimmedTag.KeyPoints.Count);
        OverviewExplorersAbandonedForestTrailAfterTheFirstKeyPoint.Abandon();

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

        ResumableFortressUndergroundAfterTheFirstKeyPoint = new(ExplorerWhoCanResumeATour, TourSeed.PublishedFortressUndergroundWithPreview.Id, new Location(45.2530, 19.8620));
        ResumableFortressUndergroundAfterTheFirstKeyPoint.CompleteKeyPoint(TourSeed.PublishedFortressUndergroundWithPreview.KeyPoints[0].Id, TourSeed.PublishedFortressUndergroundWithPreview.KeyPoints.Count);
        ResumableFortressUndergroundAfterTheFirstKeyPoint.Abandon();

        // Resuming at a past moment is the only way to move the last activity outside the seven days.
        ExpiredFortressUndergroundAfterTheFirstKeyPoint = new(ExplorerWhoIsTooLateToResumeATour, TourSeed.PublishedFortressUndergroundWithPreview.Id, new Location(45.2530, 19.8620));
        ExpiredFortressUndergroundAfterTheFirstKeyPoint.CompleteKeyPoint(TourSeed.PublishedFortressUndergroundWithPreview.KeyPoints[0].Id, TourSeed.PublishedFortressUndergroundWithPreview.KeyPoints.Count);
        ExpiredFortressUndergroundAfterTheFirstKeyPoint.Abandon();
        ExpiredFortressUndergroundAfterTheFirstKeyPoint.Resume(DateTime.UtcNow.AddDays(-8), true);
        ExpiredFortressUndergroundAfterTheFirstKeyPoint.Abandon();

        ResumedFortressUnderground = new(ExplorerWhoResumedATour, TourSeed.PublishedFortressUndergroundWithPreview.Id, new Location(45.2530, 19.8620));
        ResumedFortressUnderground.Abandon();
        ResumedFortressUnderground.Resume(DateTime.UtcNow, true);

        StartedOverExplorersActiveFortressUnderground = new(ExplorerWhoStartedATourOver, TourSeed.PublishedFortressUndergroundWithPreview.Id, new Location(45.2530, 19.8620));

        OverviewExplorersActivePalic = new(ExplorerWithAnExecutionOfEachStatus, TourSeed.PublishedPalicWithoutPreview.Id, new Location(46.0990, 19.7600));
    }

    public static TourExecution[] All => [ExplorersActiveVineyards, SecondExplorersAbandonedVineyards, ExplorersAbandonedFortressUndergroundAfterTheFirstKeyPoint, ThirdExplorersActiveFortressUndergroundAfterTwoKeyPoints, SecondExplorersCompletedMonasteries, MixedExplorersCompletedMonasteries, MixedExplorersAbandonedForestTrailAfterTheFirstKeyPoint, MixedExplorersActivePalic, RepeatingExplorersFirstCompletedMonasteries, RepeatingExplorersSecondCompletedMonasteries, ArchivedTourExplorersCompletedSalashes, ForestExplorersCompletedForestTrail, ForestExplorersCompletedPalic, ReturningExplorersCompletedMonasteries, ReturningExplorersLaterAbandonedMonasteries, ResumableFortressUndergroundAfterTheFirstKeyPoint, ExpiredFortressUndergroundAfterTheFirstKeyPoint, ResumedFortressUnderground, StartedOverExplorersAbandonedFortressUndergroundAfterTheFirstKeyPoint, StartedOverExplorersActiveFortressUnderground, OverviewExplorersMonasteriesCompletedInTwoHours, OverviewExplorersAbandonedForestTrailAfterTheFirstKeyPoint, OverviewExplorersActivePalic];
}

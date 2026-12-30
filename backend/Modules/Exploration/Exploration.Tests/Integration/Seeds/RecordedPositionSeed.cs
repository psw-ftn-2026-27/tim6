using Exploration.Domain.RecordedPositions;
using Exploration.Domain.Tours;

namespace Exploration.Tests.Integration.Seeds;

internal static class RecordedPositionSeed
{
    public static readonly RecordedPosition ThirdExplorersFortressUndergroundStart = new(
        TourExecutionSeed.ThirdExplorersActiveFortressUndergroundAfterTwoKeyPoints.Id,
        new Location(45.2530, 19.8620),
        TourExecutionSeed.ThirdExplorersActiveFortressUndergroundAfterTwoKeyPoints.StartedAt,
        1);

    public static readonly RecordedPosition ThirdExplorersFortressUndergroundAtTheFirstKeyPoint = new(
        TourExecutionSeed.ThirdExplorersActiveFortressUndergroundAfterTwoKeyPoints.Id,
        new Location(45.2528, 19.8628),
        TourExecutionSeed.ThirdExplorersActiveFortressUndergroundAfterTwoKeyPoints.StartedAt.AddSeconds(10),
        1);

    public static readonly RecordedPosition ThirdExplorersFortressUndergroundAtTheSecondKeyPoint = new(
        TourExecutionSeed.ThirdExplorersActiveFortressUndergroundAfterTwoKeyPoints.Id,
        new Location(45.2515, 19.8650),
        TourExecutionSeed.ThirdExplorersActiveFortressUndergroundAfterTwoKeyPoints.StartedAt.AddSeconds(20),
        1);

    public static readonly RecordedPosition ResumedFortressUndergroundStart = new(
        TourExecutionSeed.ResumedFortressUnderground.Id,
        new Location(45.2530, 19.8620),
        TourExecutionSeed.ResumedFortressUnderground.StartedAt.AddSeconds(0),
        1);

    public static readonly RecordedPosition ResumedFortressUndergroundBeforeAbandoning = new(
        TourExecutionSeed.ResumedFortressUnderground.Id,
        new Location(45.2532, 19.8622),
        TourExecutionSeed.ResumedFortressUnderground.StartedAt.AddSeconds(10),
        1);

    public static readonly RecordedPosition ResumedFortressUndergroundAtTheResumption = new(
        TourExecutionSeed.ResumedFortressUnderground.Id,
        new Location(45.2600, 19.8700),
        TourExecutionSeed.ResumedFortressUnderground.StartedAt.AddSeconds(60),
        2);

    public static readonly RecordedPosition ResumedFortressUndergroundAfterTheResumption = new(
        TourExecutionSeed.ResumedFortressUnderground.Id,
        new Location(45.2603, 19.8704),
        TourExecutionSeed.ResumedFortressUnderground.StartedAt.AddSeconds(70),
        2);

    public static readonly RecordedPosition OverviewExplorersMonasteriesStart = new(
        TourExecutionSeed.OverviewExplorersMonasteriesCompletedInTwoHours.Id,
        new Location(45.1200, 19.9400),
        TourExecutionSeed.OverviewExplorersMonasteriesCompletedInTwoHours.StartedAt.AddSeconds(0),
        1);

    public static readonly RecordedPosition OverviewExplorersMonasteriesEnd = new(
        TourExecutionSeed.OverviewExplorersMonasteriesCompletedInTwoHours.Id,
        new Location(45.1390, 19.8780),
        TourExecutionSeed.OverviewExplorersMonasteriesCompletedInTwoHours.StartedAt.AddSeconds(10),
        1);

    public static readonly RecordedPosition OverviewExplorersForestTrailStart = new(
        TourExecutionSeed.OverviewExplorersAbandonedForestTrailAfterTheFirstKeyPoint.Id,
        new Location(45.1660, 19.9030),
        TourExecutionSeed.OverviewExplorersAbandonedForestTrailAfterTheFirstKeyPoint.StartedAt.AddSeconds(0),
        1);

    public static readonly RecordedPosition OverviewExplorersForestTrailBeforeAbandoning = new(
        TourExecutionSeed.OverviewExplorersAbandonedForestTrailAfterTheFirstKeyPoint.Id,
        new Location(45.1640, 19.9050),
        TourExecutionSeed.OverviewExplorersAbandonedForestTrailAfterTheFirstKeyPoint.StartedAt.AddSeconds(10),
        1);

    public static RecordedPosition[] All =>
    [
        ThirdExplorersFortressUndergroundAtTheSecondKeyPoint,
        ThirdExplorersFortressUndergroundStart,
        ThirdExplorersFortressUndergroundAtTheFirstKeyPoint,
        ResumedFortressUndergroundStart,
        ResumedFortressUndergroundBeforeAbandoning,
        ResumedFortressUndergroundAtTheResumption,
        ResumedFortressUndergroundAfterTheResumption,
        OverviewExplorersMonasteriesStart,
        OverviewExplorersMonasteriesEnd,
        OverviewExplorersForestTrailStart,
        OverviewExplorersForestTrailBeforeAbandoning
    ];
}

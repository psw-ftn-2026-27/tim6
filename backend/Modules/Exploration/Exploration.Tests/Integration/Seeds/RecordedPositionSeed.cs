using Exploration.Domain.RecordedPositions;
using Exploration.Domain.Tours;

namespace Exploration.Tests.Integration.Seeds;

internal static class RecordedPositionSeed
{
    public static readonly RecordedPosition ThirdExplorersFortressUndergroundStart = new(
        TourExecutionSeed.ThirdExplorersActiveFortressUndergroundAfterTwoKeyPoints.Id,
        new Location(45.2530, 19.8620),
        TourExecutionSeed.ThirdExplorersActiveFortressUndergroundAfterTwoKeyPoints.StartedAt);

    public static readonly RecordedPosition ThirdExplorersFortressUndergroundAtTheFirstKeyPoint = new(
        TourExecutionSeed.ThirdExplorersActiveFortressUndergroundAfterTwoKeyPoints.Id,
        new Location(45.2528, 19.8628),
        TourExecutionSeed.ThirdExplorersActiveFortressUndergroundAfterTwoKeyPoints.StartedAt.AddSeconds(10));

    public static readonly RecordedPosition ThirdExplorersFortressUndergroundAtTheSecondKeyPoint = new(
        TourExecutionSeed.ThirdExplorersActiveFortressUndergroundAfterTwoKeyPoints.Id,
        new Location(45.2515, 19.8650),
        TourExecutionSeed.ThirdExplorersActiveFortressUndergroundAfterTwoKeyPoints.StartedAt.AddSeconds(20));

    public static RecordedPosition[] All =>
    [
        ThirdExplorersFortressUndergroundAtTheSecondKeyPoint,
        ThirdExplorersFortressUndergroundStart,
        ThirdExplorersFortressUndergroundAtTheFirstKeyPoint
    ];
}

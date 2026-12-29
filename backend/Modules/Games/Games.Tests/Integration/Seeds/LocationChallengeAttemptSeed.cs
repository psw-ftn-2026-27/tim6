using Games.Domain.LocationChallengeAttempts;
using Shared.Tests;

namespace Games.Tests.Integration.Seeds;

internal static class LocationChallengeAttemptSeed
{
    public static readonly LocationChallengeAttempt ExplorersOpenBridgeViewsWithFirstPointRevealed;
    public static readonly LocationChallengeAttempt ExplorersCompletedSquareStatues;
    public static readonly LocationChallengeAttempt ExplorersOpenCityArcadesWithNothingRevealed;
    public static readonly LocationChallengeAttempt ExplorerWithRecordedTotalXpsCompletedSquareStatues;
    public static readonly LocationChallengeAttempt ExplorerWithRecordedTotalXpsOpenBridgeViewsWithFirstPointRevealed;
    public static readonly LocationChallengeAttempt ExplorerOneLocationChallengeFromFinishingAPlansOpenBridgeViewsWithFirstPointRevealed;

    static LocationChallengeAttemptSeed()
    {
        ExplorersOpenBridgeViewsWithFirstPointRevealed = new(LocationChallengeSeed.PublishedBridgeViews.Id, WellKnownUsers.Explorer, 150);
        ExplorersOpenBridgeViewsWithFirstPointRevealed.Reveal(LocationChallengeSeed.PublishedBridgeViews.HiddenPoints[0].Id);

        ExplorersCompletedSquareStatues = new(LocationChallengeSeed.PublishedSquareStatues.Id, WellKnownUsers.Explorer, 90);
        ExplorersCompletedSquareStatues.Reveal(LocationChallengeSeed.PublishedSquareStatues.HiddenPoints[0].Id);
        ExplorersCompletedSquareStatues.Complete();

        ExplorersOpenCityArcadesWithNothingRevealed = new(LocationChallengeSeed.PublishedCityArcades.Id, WellKnownUsers.Explorer, 120);

        // Goes with ChallengeProgressSeed.ExplorerWithRecordedTotalXpSolvedSquareStatues.
        ExplorerWithRecordedTotalXpsCompletedSquareStatues = new(LocationChallengeSeed.PublishedSquareStatues.Id, ExplorerExperienceSeed.ExplorerWithRecordedTotalXp, 90);
        ExplorerWithRecordedTotalXpsCompletedSquareStatues.Reveal(LocationChallengeSeed.PublishedSquareStatues.HiddenPoints[0].Id);
        ExplorerWithRecordedTotalXpsCompletedSquareStatues.Complete();

        ExplorerWithRecordedTotalXpsOpenBridgeViewsWithFirstPointRevealed = new(LocationChallengeSeed.PublishedBridgeViews.Id, ExplorerExperienceSeed.ExplorerWithRecordedTotalXp, 150);
        ExplorerWithRecordedTotalXpsOpenBridgeViewsWithFirstPointRevealed.Reveal(LocationChallengeSeed.PublishedBridgeViews.HiddenPoints[0].Id);

        // The last challenge left in GamePlanSeed.ActivePlanOneLocationChallengeFromFinishing.
        ExplorerOneLocationChallengeFromFinishingAPlansOpenBridgeViewsWithFirstPointRevealed = new(LocationChallengeSeed.PublishedBridgeViews.Id, GamePlanSeed.ExplorerOneLocationChallengeFromFinishingAPlan, 150);
        ExplorerOneLocationChallengeFromFinishingAPlansOpenBridgeViewsWithFirstPointRevealed.Reveal(LocationChallengeSeed.PublishedBridgeViews.HiddenPoints[0].Id);
    }

    public static LocationChallengeAttempt[] All => [ExplorersOpenBridgeViewsWithFirstPointRevealed, ExplorersCompletedSquareStatues, ExplorersOpenCityArcadesWithNothingRevealed, ExplorerWithRecordedTotalXpsCompletedSquareStatues, ExplorerWithRecordedTotalXpsOpenBridgeViewsWithFirstPointRevealed, ExplorerOneLocationChallengeFromFinishingAPlansOpenBridgeViewsWithFirstPointRevealed];
}

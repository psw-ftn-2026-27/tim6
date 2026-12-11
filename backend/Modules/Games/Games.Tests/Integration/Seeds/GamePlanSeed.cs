using Games.Domain.Challenges;
using Games.Domain.GamePlanning;
using Games.Domain.GamePlans;
using Shared.Tests;

namespace Games.Tests.Integration.Seeds;

internal static class GamePlanSeed
{
    // Started half an hour before the explorer solved the museum street quiz (see
    // ChallengeProgressSeed). The riverside parks quiz was retired and so is no longer part of it.
    public static readonly GamePlan ExplorerActivePlan = new(WellKnownUsers.Explorer,
        new PlanRequest(new Location(45.2560, 19.8420), new Location(45.2520, 19.8650), 60, [ChallengeTheme.Sights]),
        [QuizSeed.PublishedFortressGates.Id, QuizSeed.PublishedMuseumStreet.Id, QuizSeed.RetiredRiversideParks.Id],
        new DateTime(2026, 11, 2, 9, 30, 0, DateTimeKind.Utc));

    public static GamePlan[] All => [ExplorerActivePlan];
}

using Games.Domain.Challenges;
using Games.Domain.ExplorerExperiences;
using Games.Domain.GamePlanning;
using Games.Domain.GamePlans;
using Shared.Tests;

namespace Games.Tests.Integration.Seeds;

internal static class GamePlanSeed
{
    public static readonly Guid ExplorerOneQuizFromFinishingAPlan = Guid.Parse("00000000-0000-0000-0000-000000000008");
    public static readonly Guid ExplorerOneLocationChallengeFromFinishingAPlan = Guid.Parse("00000000-0000-0000-0000-000000000009");
    public static readonly Guid ExplorerWithAPlanOfOneUnsolvedQuiz = Guid.Parse("00000000-0000-0000-0000-00000000000a");
    public static readonly Guid ExplorerWithEndedPlans = Guid.Parse("00000000-0000-0000-0000-00000000000b");

    // Started half an hour before the explorer solved the museum street quiz (see
    // ChallengeProgressSeed). The riverside parks quiz was retired and so is no longer part of it.
    // Its deadline has passed.
    public static readonly GamePlan ExplorerActivePlan;

    // The museum street quiz is already solved in it (see ChallengeProgressSeed), so the old town
    // quiz is the last challenge left, and the deadline is hours away.
    public static readonly GamePlan ActivePlanOneQuizFromFinishing;

    // The first hidden point of the bridge views challenge is already revealed (see
    // LocationChallengeAttemptSeed), so revealing the second one finishes the plan.
    public static readonly GamePlan ActivePlanOneLocationChallengeFromFinishing;

    public static readonly GamePlan ActivePlanOfOneUnsolvedSynagogueYardQuiz;

    // The explorer's plans, the older one abandoned and the newer one completed by the museum street
    // quiz; both quizzes were solved with the attempts in QuizAttemptSeed.
    public static readonly GamePlan AbandonedPlanOfExplorerWithEndedPlans;
    public static readonly GamePlan SucceededPlanOfExplorerWithEndedPlans;

    public static readonly GamePlan SecondExplorerExpiredPlan;

    static GamePlanSeed()
    {
        ExplorerActivePlan = new(WellKnownUsers.Explorer,
            new PlanRequest(new Location(45.2560, 19.8420), new Location(45.2520, 19.8650), 60, [ChallengeTheme.Sights]),
            [QuizSeed.PublishedFortressGates.Id, QuizSeed.PublishedMuseumStreet.Id, QuizSeed.RetiredRiversideParks.Id],
            new DateTime(2026, 11, 2, 9, 30, 0, DateTimeKind.Utc));

        ActivePlanOneQuizFromFinishing = new(ExplorerOneQuizFromFinishingAPlan,
            new PlanRequest(new Location(45.2560, 19.8420), new Location(45.2520, 19.8650), 480, [ChallengeTheme.Sights]),
            [QuizSeed.PublishedMuseumStreet.Id, QuizSeed.PublishedOldTown.Id],
            DateTime.UtcNow.AddMinutes(-10));

        ActivePlanOneLocationChallengeFromFinishing = new(ExplorerOneLocationChallengeFromFinishingAPlan,
            new PlanRequest(new Location(45.2560, 19.8420), new Location(45.2520, 19.8650), 480, [ChallengeTheme.Sights]),
            [LocationChallengeSeed.PublishedBridgeViews.Id],
            DateTime.UtcNow.AddMinutes(-10));

        ActivePlanOfOneUnsolvedSynagogueYardQuiz = new(ExplorerWithAPlanOfOneUnsolvedQuiz,
            new PlanRequest(new Location(45.2560, 19.8420), new Location(45.2520, 19.8650), 480, [ChallengeTheme.Sights]),
            [QuizSeed.PublishedSynagogueYard.Id],
            DateTime.UtcNow.AddMinutes(-10));

        var endedPlanChallengeIds = new List<Guid> { QuizSeed.PublishedFortressGates.Id, QuizSeed.PublishedMuseumStreet.Id };

        AbandonedPlanOfExplorerWithEndedPlans = new(ExplorerWithEndedPlans,
            new PlanRequest(new Location(45.2560, 19.8420), new Location(45.2520, 19.8650), 60, [ChallengeTheme.Sights]),
            endedPlanChallengeIds,
            new DateTime(2026, 11, 10, 10, 0, 0, DateTimeKind.Utc));
        AbandonedPlanOfExplorerWithEndedPlans.Abandon(new DateTime(2026, 11, 10, 10, 30, 0, DateTimeKind.Utc),
            endedPlanChallengeIds, new Dictionary<Guid, DateTime>());

        SucceededPlanOfExplorerWithEndedPlans = new(ExplorerWithEndedPlans,
            new PlanRequest(new Location(45.2560, 19.8420), new Location(45.2520, 19.8650), 60, [ChallengeTheme.Sights]),
            endedPlanChallengeIds,
            new DateTime(2026, 11, 20, 10, 0, 0, DateTimeKind.Utc));
        // The moments and the bonus follow the two attempts, which QuizAttemptSeed builds from this class.
        SucceededPlanOfExplorerWithEndedPlans.Settle(endedPlanChallengeIds,
            new Dictionary<Guid, DateTime>
            {
                [QuizSeed.PublishedFortressGates.Id] = new DateTime(2026, 11, 20, 10, 10, 0, DateTimeKind.Utc),
                [QuizSeed.PublishedMuseumStreet.Id] = new DateTime(2026, 11, 20, 10, 20, 0, DateTimeKind.Utc)
            },
            new DateTime(2026, 11, 20, 10, 20, 0, DateTimeKind.Utc));
        SucceededPlanOfExplorerWithEndedPlans.RecordBonus(new XpAward(PlanSettler.BonusXp, 170, 190),
            QuizSeed.PublishedMuseumStreet.Id);

        SecondExplorerExpiredPlan = new(WellKnownUsers.SecondExplorer,
            new PlanRequest(new Location(45.2560, 19.8420), new Location(45.2520, 19.8650), 60, [ChallengeTheme.Sights]),
            [QuizSeed.PublishedFortressGates.Id],
            new DateTime(2026, 11, 5, 10, 0, 0, DateTimeKind.Utc));
        SecondExplorerExpiredPlan.Expire([QuizSeed.PublishedFortressGates.Id], new Dictionary<Guid, DateTime>());
    }

    public static GamePlan[] All =>
        [ExplorerActivePlan, ActivePlanOneQuizFromFinishing, ActivePlanOneLocationChallengeFromFinishing,
        ActivePlanOfOneUnsolvedSynagogueYardQuiz, AbandonedPlanOfExplorerWithEndedPlans, SucceededPlanOfExplorerWithEndedPlans,
        SecondExplorerExpiredPlan];
}

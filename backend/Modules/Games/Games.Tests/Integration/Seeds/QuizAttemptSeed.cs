using Games.Domain.ExplorerExperiences;
using Games.Domain.QuizAttempts;
using Games.Domain.Quizzes;

namespace Games.Tests.Integration.Seeds;

internal static class QuizAttemptSeed
{
    public static readonly QuizAttempt ExplorerWithRecordedTotalXpHalfCorrectOnFortressGates;
    // The two attempts that solved the succeeded plan of GamePlanSeed.ExplorerWithEndedPlans, the
    // second one completing it.
    public static readonly QuizAttempt ExplorerWithEndedPlansSolvedFortressGates;
    public static readonly QuizAttempt ExplorerWithEndedPlansSolvedMuseumStreet;

    static QuizAttemptSeed()
    {
        List<SelectedAnswer> halfCorrectAnswers = [new SelectedAnswer(0, 0), new SelectedAnswer(1, 1)];
        var halfCorrectScore = QuizSeed.PublishedFortressGates.Grade(halfCorrectAnswers);
        ExplorerWithRecordedTotalXpHalfCorrectOnFortressGates = new(QuizSeed.PublishedFortressGates.Id, ExplorerExperienceSeed.ExplorerWithRecordedTotalXp,
            halfCorrectAnswers, halfCorrectScore, ExplorerExperienceSeed.FortressGatesAward, new DateTime(2026, 11, 4, 10, 0, 0, DateTimeKind.Utc));

        List<SelectedAnswer> correctFortressGatesAnswers = [new SelectedAnswer(0, 0), new SelectedAnswer(1, 0)];
        ExplorerWithEndedPlansSolvedFortressGates = new(QuizSeed.PublishedFortressGates.Id, GamePlanSeed.ExplorerWithEndedPlans,
            correctFortressGatesAnswers, QuizSeed.PublishedFortressGates.Grade(correctFortressGatesAnswers),
            new XpAward(100, 0, 100), new DateTime(2026, 11, 20, 10, 10, 0, DateTimeKind.Utc));

        List<SelectedAnswer> correctMuseumStreetAnswers = [new SelectedAnswer(0, 0)];
        ExplorerWithEndedPlansSolvedMuseumStreet = new(QuizSeed.PublishedMuseumStreet.Id, GamePlanSeed.ExplorerWithEndedPlans,
            correctMuseumStreetAnswers, QuizSeed.PublishedMuseumStreet.Grade(correctMuseumStreetAnswers),
            new XpAward(70, 100, 170), new DateTime(2026, 11, 20, 10, 20, 0, DateTimeKind.Utc));
    }

    public static QuizAttempt[] All =>
        [ExplorerWithRecordedTotalXpHalfCorrectOnFortressGates, ExplorerWithEndedPlansSolvedFortressGates, ExplorerWithEndedPlansSolvedMuseumStreet];
}

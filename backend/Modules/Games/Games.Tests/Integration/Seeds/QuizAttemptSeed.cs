using Games.Domain.QuizAttempts;
using Games.Domain.Quizzes;

namespace Games.Tests.Integration.Seeds;

internal static class QuizAttemptSeed
{
    public static readonly QuizAttempt ExplorerWithRecordedTotalXpHalfCorrectOnFortressGates;

    static QuizAttemptSeed()
    {
        List<SelectedAnswer> halfCorrectAnswers = [new SelectedAnswer(0, 0), new SelectedAnswer(1, 1)];
        var halfCorrectScore = QuizSeed.PublishedFortressGates.Grade(halfCorrectAnswers);
        ExplorerWithRecordedTotalXpHalfCorrectOnFortressGates = new(QuizSeed.PublishedFortressGates.Id, ExplorerExperienceSeed.ExplorerWithRecordedTotalXp,
            halfCorrectAnswers, halfCorrectScore, ExplorerExperienceSeed.FortressGatesAward, new DateTime(2026, 11, 4, 10, 0, 0, DateTimeKind.Utc));
    }

    public static QuizAttempt[] All => [ExplorerWithRecordedTotalXpHalfCorrectOnFortressGates];
}

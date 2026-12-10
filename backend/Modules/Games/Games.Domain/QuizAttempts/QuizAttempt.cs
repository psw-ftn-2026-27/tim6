using Games.Domain.ExplorerExperiences;
using Games.Domain.Quizzes;
using Shared.Domain;

namespace Games.Domain.QuizAttempts;

// One finished attempt at a quiz: every answer the tourist gave and what the attempt earned.
public sealed class QuizAttempt : AggregateRoot
{
    private readonly List<SelectedAnswer> _answers = [];

    public Guid QuizId { get; private set; }
    public Guid TouristId { get; private set; }
    public IReadOnlyList<SelectedAnswer> Answers => _answers;
    public int CorrectAnswers { get; private set; }
    public int QuestionCount { get; private set; }
    // Equal to XpAward.Amount for every new attempt. It stays because an attempt from before levels
    // were introduced has no XpAward, and its result still shows what it added.
    public int AwardedXp { get; private set; }
    public bool SolvedQuiz { get; private set; }
    // An attempt from before levels were introduced has none.
    public XpAward? XpAward { get; private set; }
    public DateTime FinishedAt { get; private set; }

    private QuizAttempt() { }

    public QuizAttempt(Guid quizId, Guid touristId, List<SelectedAnswer> answers, QuizScore score, XpAward xpAward,
        DateTime finishedAt)
        : base(Guid.NewGuid())
    {
        QuizId = quizId;
        TouristId = touristId;
        _answers.AddRange(answers);
        CorrectAnswers = score.CorrectAnswers;
        QuestionCount = answers.Count;
        AwardedXp = xpAward.Amount;
        SolvedQuiz = score.AllCorrect;
        XpAward = xpAward;
        FinishedAt = finishedAt;
    }
}

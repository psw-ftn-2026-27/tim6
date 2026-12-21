using Games.Application.ExplorerExperiences;
using Games.Application.QuizSolving;

namespace Games.Application.QuizAttempts;

public interface IQuizAttemptReadRepository
{
    Task<QuizAttemptResultDto?> GetResultAsync(Guid attemptId, Guid touristId);
    Task<RecordedXpAwardDto?> GetXpAwardAsync(Guid attemptId);
    // Null unless the attempt solved the quiz that completed one of the tourist's plans.
    Task<RecordedXpAwardDto?> GetPlanBonusAsync(Guid attemptId);
}

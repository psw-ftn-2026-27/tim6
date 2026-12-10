using Games.Application.ChallengeMap;
using Games.Application.GamePlanning;
using Games.Application.QuizAuthoring;
using Games.Application.QuizSolving;

namespace Games.Application.Quizzes;

public interface IQuizReadRepository
{
    Task<List<QuizDto>> GetAllAsync();
    Task<List<QuizOnMapDto>> GetPublishedForMapAsync(Guid touristId);
    // Published quizzes with a theme and a duration, with whether the explorer has solved each.
    Task<List<ChallengeForPlanDto>> GetPublishedForPlanAsync(Guid explorerId);
    Task<List<PartiallySolvedQuizDto>> GetPartiallySolvedAsync(Guid touristId);
}

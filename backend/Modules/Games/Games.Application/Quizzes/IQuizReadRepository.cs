using Games.Application.ChallengeMap;
using Games.Application.QuizAuthoring;
using Games.Application.QuizSolving;

namespace Games.Application.Quizzes;

public interface IQuizReadRepository
{
    Task<List<QuizDto>> GetAllAsync();
    Task<List<QuizOnMapDto>> GetPublishedForMapAsync(Guid touristId);
    Task<List<PartiallySolvedQuizDto>> GetPartiallySolvedAsync(Guid touristId);
}

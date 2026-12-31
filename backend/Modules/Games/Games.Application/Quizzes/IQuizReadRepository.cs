using Games.Application.ChallengeMap;
using Games.Application.GamePlanning;
using Games.Application.QuizAuthoring;
using Games.Application.QuizSolving;
using Games.Application.SpotSuggestionReviewing;
using Games.Domain.Challenges;

namespace Games.Application.Quizzes;

public interface IQuizReadRepository
{
    Task<List<QuizDto>> GetAllAsync();
    Task<List<QuizOnMapDto>> GetPublishedForMapAsync(Guid touristId);
    // Published quizzes with a theme and a duration, with whether the explorer has solved each.
    Task<List<ChallengeForPlanDto>> GetPublishedForPlanAsync(Guid explorerId);
    Task<List<PartiallySolvedQuizDto>> GetPartiallySolvedAsync(Guid touristId);
    // Every challenge that is not archived and has a location in an area that covers the circle
    // around the location, drafts included; the caller keeps those within the radius.
    Task<List<NearbyChallengeDto>> GetAroundAsync(Location location, double radiusInMeters);
    // The XP of all published ones together, zero when there is none.
    Task<int> SumPublishedXpAsync();
}

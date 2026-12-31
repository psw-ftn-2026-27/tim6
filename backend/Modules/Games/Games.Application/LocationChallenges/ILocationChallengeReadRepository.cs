using Games.Application.GamePlanning;
using Games.Application.LocationChallengeAuthoring;
using Games.Application.LocationChallengeSolving;
using Games.Application.SpotSuggestionReviewing;
using Games.Domain.Challenges;
using Shared.Domain;

namespace Games.Application.LocationChallenges;

public interface ILocationChallengeReadRepository
{
    Task<List<LocationChallengeDto>> GetAllAsync();
    // Published challenges with a theme and a duration, with whether the explorer has solved each.
    Task<List<ChallengeForPlanDto>> GetPublishedForPlanAsync(Guid explorerId);
    Task<PageResult<AvailableLocationChallengeDto>> GetAvailableAsync(Guid explorerId,
        AvailableLocationChallengeQuery query);
    // Every challenge that is not archived and has a location in an area that covers the circle
    // around the location, drafts included; the caller keeps those within the radius.
    Task<List<NearbyChallengeDto>> GetAroundAsync(Location location, double radiusInMeters);
    // The XP of all published ones together, zero when there is none.
    Task<int> SumPublishedXpAsync();
}

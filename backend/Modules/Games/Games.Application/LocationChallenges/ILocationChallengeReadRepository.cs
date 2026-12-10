using Games.Application.GamePlanning;
using Games.Application.LocationChallengeAuthoring;
using Games.Application.LocationChallengeSolving;
using Shared.Domain;

namespace Games.Application.LocationChallenges;

public interface ILocationChallengeReadRepository
{
    Task<List<LocationChallengeDto>> GetAllAsync();
    // Published challenges with a theme and a duration, with whether the explorer has solved each.
    Task<List<ChallengeForPlanDto>> GetPublishedForPlanAsync(Guid explorerId);
    Task<PageResult<AvailableLocationChallengeDto>> GetAvailableAsync(Guid explorerId,
        AvailableLocationChallengeQuery query);
}

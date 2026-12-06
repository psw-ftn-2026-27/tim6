using Exploration.Application.CompletedTourSharing;
using Exploration.Application.TourExecuting;

namespace Exploration.Application.TourExecutions;

public interface ITourExecutionReadRepository
{
    Task<List<UnlockedKeyPointDto>> GetUnlockedSecretsAsync(Guid touristId, Guid tourId);
    Task<List<CompletedTourDto>> GetCompletedToursByUsersAsync(List<Guid> userIds);
    Task<List<Guid>> GetUserIdsWithCompletedTourTaggedAsync(List<string> tags);
}

using Social.Application.ActivityPlanning;

namespace Social.Application.ActivityProposals;

public interface IActivityProposalReadRepository
{
    Task<List<ActivityProposalDto>> GetByTripAsync(Guid tripId, List<Guid> memberIds, Guid userId);
    Task<List<Guid>> GetProposedTourIdsAsync(Guid tripId);
}

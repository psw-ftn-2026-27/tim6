using Social.Domain.ActivityProposals;

namespace Social.Application.ActivityProposals;

public interface IActivityProposalRepository
{
    Task<ActivityProposal?> GetByIdAsync(Guid tripId, Guid id);
    Task<ActivityProposal?> GetByTourAsync(Guid tripId, Guid tourId);
    Task<List<ActivityProposal>> GetByTripAsync(Guid tripId);
    void Add(ActivityProposal proposal);
    void RemoveRange(List<ActivityProposal> proposals);
}

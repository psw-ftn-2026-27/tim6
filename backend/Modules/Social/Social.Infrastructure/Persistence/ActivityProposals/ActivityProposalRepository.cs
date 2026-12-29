using Microsoft.EntityFrameworkCore;
using Social.Application.ActivityProposals;
using Social.Domain.ActivityProposals;

namespace Social.Infrastructure.Persistence.ActivityProposals;

internal sealed class ActivityProposalRepository : IActivityProposalRepository
{
    private readonly SocialDbContext _dbContext;

    public ActivityProposalRepository(SocialDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<ActivityProposal?> GetByIdAsync(Guid tripId, Guid id)
    {
        return _dbContext.ActivityProposals
            .FirstOrDefaultAsync(proposal => proposal.TripId == tripId && proposal.Id == id);
    }

    public Task<ActivityProposal?> GetByTourAsync(Guid tripId, Guid tourId)
    {
        return _dbContext.ActivityProposals
            .FirstOrDefaultAsync(proposal => proposal.TripId == tripId && proposal.TourId == tourId);
    }

    public Task<List<ActivityProposal>> GetByTripAsync(Guid tripId)
    {
        return _dbContext.ActivityProposals
            .Where(proposal => proposal.TripId == tripId)
            .ToListAsync();
    }

    public void Add(ActivityProposal proposal)
    {
        _dbContext.ActivityProposals.Add(proposal);
    }

    public void RemoveRange(List<ActivityProposal> proposals)
    {
        _dbContext.ActivityProposals.RemoveRange(proposals);
    }
}

using Microsoft.EntityFrameworkCore;
using Social.Application.ActivityPlanning;
using Social.Application.ActivityProposals;

namespace Social.Infrastructure.Persistence.ActivityProposals;

internal sealed class ActivityProposalReadRepository : IActivityProposalReadRepository
{
    private readonly SocialDbContext _dbContext;

    public ActivityProposalReadRepository(SocialDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    // Proposals with the same number of votes are ordered by ID, so their order does not change between requests.
    public Task<List<ActivityProposalDto>> GetByTripAsync(Guid tripId, Guid userId)
    {
        return _dbContext.ActivityProposals
            .Where(proposal => proposal.TripId == tripId)
            .OrderByDescending(proposal => proposal.Votes.Count)
            .ThenBy(proposal => proposal.Id)
            .Select(proposal => new ActivityProposalDto(
                proposal.Id,
                proposal.ProposerId,
                null,
                proposal.TourId == null ? null : new ProposedTourDto(proposal.TourId.Value, null, null, null),
                proposal.Location == null
                    ? null
                    : new ProposedLocationDto(proposal.Location.Name, proposal.Location.Latitude, proposal.Location.Longitude),
                proposal.Votes.Count,
                proposal.Votes.Any(vote => vote.UserId == userId)))
            .ToListAsync();
    }

    public Task<List<Guid>> GetProposedTourIdsAsync(Guid tripId)
    {
        return _dbContext.ActivityProposals
            .Where(proposal => proposal.TripId == tripId && proposal.TourId != null)
            .Select(proposal => proposal.TourId!.Value)
            .ToListAsync();
    }
}

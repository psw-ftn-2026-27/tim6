using Games.Application.TeamInvitations;
using Games.Domain.TeamInvitations;
using Microsoft.EntityFrameworkCore;

namespace Games.Infrastructure.Persistence.TeamInvitations;

internal sealed class TeamInvitationRepository : ITeamInvitationRepository
{
    private readonly GamesDbContext _dbContext;

    public TeamInvitationRepository(GamesDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<TeamInvitation?> GetByIdAsync(Guid id)
    {
        return _dbContext.TeamInvitations.FirstOrDefaultAsync(invitation => invitation.Id == id);
    }

    public Task<TeamInvitation?> GetActiveOfTeamAsync(Guid teamId)
    {
        return _dbContext.TeamInvitations.FirstOrDefaultAsync(invitation =>
            invitation.TeamId == teamId && invitation.Status == TeamInvitationStatus.Active);
    }

    public Task<TeamInvitation?> GetLatestOfTeamAsync(Guid teamId)
    {
        return _dbContext.TeamInvitations
            .Where(invitation => invitation.TeamId == teamId)
            .OrderByDescending(invitation => invitation.SentAt)
            .FirstOrDefaultAsync();
    }

    public Task<List<TeamInvitation>> GetActiveWithAnyAsync(List<Guid> touristIds)
    {
        return _dbContext.TeamInvitations
            .Where(invitation => invitation.Status == TeamInvitationStatus.Active
                && (touristIds.Contains(invitation.InviterId)
                    || invitation.InvitedIds.Any(invitedId => touristIds.Contains(invitedId))))
            .ToListAsync();
    }

    public void Add(TeamInvitation invitation)
    {
        _dbContext.TeamInvitations.Add(invitation);
    }
}

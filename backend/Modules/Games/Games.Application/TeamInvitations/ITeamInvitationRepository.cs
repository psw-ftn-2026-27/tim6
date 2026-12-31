using Games.Domain.TeamInvitations;

namespace Games.Application.TeamInvitations;

public interface ITeamInvitationRepository
{
    Task<TeamInvitation?> GetByIdAsync(Guid id);
    // Null when the team has no active invitation.
    Task<TeamInvitation?> GetActiveOfTeamAsync(Guid teamId);
    // The active invitation of the team, or the last one sent; null when the team was never invited.
    Task<TeamInvitation?> GetLatestOfTeamAsync(Guid teamId);
    // Every active invitation that has at least one of the tourists as the inviter or among the invited.
    Task<List<TeamInvitation>> GetActiveWithAnyAsync(List<Guid> touristIds);
    void Add(TeamInvitation invitation);
}

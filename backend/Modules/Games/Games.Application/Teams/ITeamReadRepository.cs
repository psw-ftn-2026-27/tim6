using Games.Application.TeamManaging;

namespace Games.Application.Teams;

public interface ITeamReadRepository
{
    // A tourist has at most five teams, so the list is not paged.
    Task<List<TeamSummaryDto>> GetWithMemberAsync(Guid touristId);
    // Null when the team does not exist or the tourist is not its member.
    Task<TeamWithMemberIdsDto?> GetForMemberAsync(Guid teamId, Guid touristId);
    Task<int> CountWithMemberAsync(Guid touristId);
    // Null when the team no longer exists.
    Task<TeamWithMemberIdsDto?> GetAsync(Guid teamId);
}

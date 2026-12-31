using Games.Application.Teams;
using Identity.Contracts;
using Shared.Domain.Exceptions;
using Social.Contracts;

namespace Games.Application.TeamManaging;

public sealed class TeamManagingQueries
{
    // Shown for a member whose email Identity does not know, as in the group hunt.
    private const string UnknownMemberName = "Explorer";

    private readonly ITeamReadRepository _teamReadRepository;
    private readonly IIdentityApi _identityApi;
    private readonly ISocialApi _socialApi;

    public TeamManagingQueries(ITeamReadRepository teamReadRepository, IIdentityApi identityApi, ISocialApi socialApi)
    {
        _teamReadRepository = teamReadRepository;
        _identityApi = identityApi;
        _socialApi = socialApi;
    }

    public Task<List<TeamSummaryDto>> GetMyTeamsAsync(Guid touristId)
    {
        return _teamReadRepository.GetWithMemberAsync(touristId);
    }

    // A team is reported as missing to a tourist who is not its member. Whether the tourist follows the
    // other members comes from Social, for all of them at once (P7).
    public async Task<TeamDto> GetTeamAsync(Guid teamId, Guid touristId)
    {
        var team = await _teamReadRepository.GetForMemberAsync(teamId, touristId)
            ?? throw new NotFoundException($"Team {teamId} does not exist.");
        var users = await _identityApi.GetUsersByIdsAsync(team.MemberIds);
        var follows = await _socialApi.GetFollowStatusesAsync(touristId, team.MemberIds.Where(memberId => memberId != touristId));

        return new TeamDto(
            team.Id,
            team.Name,
            team.FormedAt,
            team.MemberIds
                .Select(memberId => new TeamMemberDto(
                    memberId,
                    users.GetValueOrDefault(memberId)?.Email ?? UnknownMemberName,
                    follows.GetValueOrDefault(memberId) == FollowState.Following))
                .ToList());
    }
}

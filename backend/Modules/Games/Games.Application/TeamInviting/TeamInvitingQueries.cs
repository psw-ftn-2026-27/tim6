using Games.Application.ChallengeProgresses;
using Games.Application.GroupHuntRuns;
using Games.Application.GroupHunts;
using Games.Application.TeamInvitations;
using Games.Application.TeamManaging;
using Games.Application.Teams;
using Games.Domain.TeamInvitations;
using Shared.Domain.Exceptions;

namespace Games.Application.TeamInviting;

public sealed class TeamInvitingQueries
{
    private readonly ITeamReadRepository _teamReadRepository;
    private readonly IGroupHuntReadRepository _huntReadRepository;
    private readonly ITeamInvitationRepository _invitationRepository;
    private readonly IGroupHuntRunRepository _runRepository;
    private readonly IChallengeProgressRepository _progressRepository;
    private readonly PlayerCommitmentsLoader _commitmentsLoader;
    private readonly TeamInviter _inviter;

    public TeamInvitingQueries(
        ITeamReadRepository teamReadRepository,
        IGroupHuntReadRepository huntReadRepository,
        ITeamInvitationRepository invitationRepository,
        IGroupHuntRunRepository runRepository,
        IChallengeProgressRepository progressRepository,
        PlayerCommitmentsLoader commitmentsLoader,
        TeamInviter inviter)
    {
        _teamReadRepository = teamReadRepository;
        _huntReadRepository = huntReadRepository;
        _invitationRepository = invitationRepository;
        _runRepository = runRepository;
        _progressRepository = progressRepository;
        _commitmentsLoader = commitmentsLoader;
        _inviter = inviter;
    }

    // The choice of one form field, so the list is not paged (P6, P9).
    public async Task<List<InvitableHuntDto>> GetInvitableHuntsAsync(Guid teamId, Guid touristId)
    {
        var team = await LoadTeamAsync(teamId, touristId);
        return await _huntReadRepository.GetInvitableAsync(touristId, team.MemberIds.Count);
    }

    // The reason is decided by TeamInviter, the same rule the commands check again. While an invitation is
    // active it is the reason not to press "Going", which counts the hunt; otherwise the reason not to
    // invite the team, before any hunt is chosen (P5, P6).
    public async Task<TeamInvitationStateDto> GetInvitationAsync(Guid teamId, Guid touristId)
    {
        await LoadTeamAsync(teamId, touristId);
        var invitation = await _invitationRepository.GetLatestOfTeamAsync(teamId);
        var commitments = await _commitmentsLoader.LoadAsync([touristId]);
        var progress = invitation is { Status: TeamInvitationStatus.Active }
            ? await _progressRepository.GetAsync(invitation.HuntId, touristId)
            : null;
        var now = DateTime.UtcNow;

        var reason = _inviter.ReasonNotFree(touristId, invitation?.Id, commitments, progress, now);
        return new TeamInvitationStateDto(invitation is null ? null : await ToDtoAsync(invitation, touristId, now), reason);
    }

    private async Task<TeamInvitationDto> ToDtoAsync(TeamInvitation invitation, Guid touristId, DateTime now)
    {
        var hunt = await _huntReadRepository.GetForInvitationAsync(invitation.HuntId);
        var run = invitation.RunId is { } runId ? await _runRepository.GetByIdAsync(runId) : null;
        return new TeamInvitationDto(
            invitation.Id,
            invitation.HuntId,
            hunt?.Name ?? string.Empty,
            hunt is not null,
            hunt?.AcceptsPlayers ?? false,
            invitation.Status,
            (int)Math.Ceiling(invitation.RemainingAt(now).TotalSeconds),
            invitation.RunId,
            invitation.IsInvited(touristId),
            run?.Members.Contains(touristId) ?? false,
            invitation.Responses
                .OrderBy(response => response.RespondedAt)
                .Select(response => new InvitationResponseDto(response.TouristId, response.IsGoing))
                .ToList());
    }

    // A team is reported as missing to a tourist who is not its member.
    private async Task<TeamWithMemberIdsDto> LoadTeamAsync(Guid teamId, Guid touristId)
    {
        return await _teamReadRepository.GetForMemberAsync(teamId, touristId)
            ?? throw new NotFoundException($"Team {teamId} does not exist.");
    }
}

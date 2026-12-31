using Games.Application.GroupHuntRuns;
using Games.Application.GroupHunts;
using Games.Application.TeamOffers;
using Games.Application.Teams;
using Games.Domain.GroupHuntRuns;
using Games.Domain.TeamOffers;
using Identity.Contracts;
using Shared.Domain.Exceptions;
using Social.Contracts;

namespace Games.Application.TeamForming;

public sealed class TeamFormingQueries
{
    // Shown for a member whose email Identity does not know, as in the group hunt.
    private const string UnknownMemberName = "Explorer";

    private readonly IGroupHuntRunRepository _runRepository;
    private readonly IGroupHuntReadRepository _huntReadRepository;
    private readonly ITeamOfferRepository _offerRepository;
    private readonly ITeamReadRepository _teamReadRepository;
    private readonly IIdentityApi _identityApi;
    private readonly ISocialApi _socialApi;

    public TeamFormingQueries(
        IGroupHuntRunRepository runRepository,
        IGroupHuntReadRepository huntReadRepository,
        ITeamOfferRepository offerRepository,
        ITeamReadRepository teamReadRepository,
        IIdentityApi identityApi,
        ISocialApi socialApi)
    {
        _runRepository = runRepository;
        _huntReadRepository = huntReadRepository;
        _offerRepository = offerRepository;
        _teamReadRepository = teamReadRepository;
        _identityApi = identityApi;
        _socialApi = socialApi;
    }

    // A run is reported as missing to a tourist who is not its member and while it is not successful.
    // Before anyone accepts there is no stored offer, so the state is asked of an offer made from the run
    // and not saved; the state is always decided by TeamOffer (P1, P3, P4).
    public async Task<TeamOfferDto> GetTeamOfferAsync(Guid runId, Guid touristId)
    {
        var offer = await _offerRepository.GetByRunIdAsync(runId) ?? await MakeUnsavedOfferAsync(runId, touristId);
        if (!offer.RunMembers.Contains(touristId))
        {
            throw new NotFoundException($"Group hunt run {runId} does not exist.");
        }
        var teamName = offer.TeamId is { } teamId ? await _teamReadRepository.GetNameAsync(teamId) : null;
        var teamCount = await _teamReadRepository.CountWithMemberAsync(touristId);
        var now = DateTime.UtcNow;

        var state = offer.StateFor(touristId, teamCount, teamName is not null, now);
        var inTeam = state == TeamOfferState.TeamFormed;
        return new TeamOfferDto(
            runId,
            state,
            (int)Math.Ceiling(offer.RemainingAt(now).TotalSeconds),
            inTeam ? offer.TeamId : null,
            inTeam ? teamName : null,
            await ToMembersAsync(offer, touristId));
    }

    private async Task<TeamOffer> MakeUnsavedOfferAsync(Guid runId, Guid touristId)
    {
        var run = await _runRepository.GetByIdAsync(runId);
        if (run is null || run.Status != GroupHuntRunStatus.Succeeded || !run.Members.Contains(touristId))
        {
            throw new NotFoundException($"Group hunt run {runId} does not exist.");
        }
        var hunt = await _huntReadRepository.GetForRunAsync(run.HuntId)
            ?? throw new NotFoundException($"Group hunt {run.HuntId} does not exist.");
        return new TeamOffer(run, hunt.Name);
    }

    // P7: whether the tourist follows the other members comes from Social, for all of them at once.
    private async Task<List<TeamOfferMemberDto>> ToMembersAsync(TeamOffer offer, Guid touristId)
    {
        var memberIds = offer.RunMembers.ToList();
        var users = await _identityApi.GetUsersByIdsAsync(memberIds);
        var follows = await _socialApi.GetFollowStatusesAsync(touristId, memberIds.Where(memberId => memberId != touristId));
        return memberIds
            .Select(memberId => new TeamOfferMemberDto(
                memberId,
                users.GetValueOrDefault(memberId)?.Email ?? UnknownMemberName,
                follows.GetValueOrDefault(memberId) == FollowState.Following,
                offer.HasAccepted(memberId)))
            .ToList();
    }
}

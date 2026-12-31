using Games.Application.ChallengeProgresses;
using Games.Application.Challenges;
using Games.Application.ExplorerExperiences;
using Games.Application.GroupHuntRuns;
using Games.Application.GroupHunts;
using Games.Domain.GroupHuntRuns;
using Identity.Contracts;
using Shared.Domain.Exceptions;

namespace Games.Application.GroupHuntPlaying;

public sealed class GroupHuntPlayingQueries
{
    // Shown for a member whose email Identity does not know.
    private const string UnknownMemberName = "Explorer";

    private readonly IGroupHuntRunRepository _runRepository;
    private readonly IGroupHuntReadRepository _huntReadRepository;
    private readonly IChallengeProgressReadRepository _progressReadRepository;
    private readonly IIdentityApi _identityApi;

    public GroupHuntPlayingQueries(
        IGroupHuntRunRepository runRepository,
        IGroupHuntReadRepository huntReadRepository,
        IChallengeProgressReadRepository progressReadRepository,
        IIdentityApi identityApi)
    {
        _runRepository = runRepository;
        _huntReadRepository = huntReadRepository;
        _progressReadRepository = progressReadRepository;
        _identityApi = identityApi;
    }

    // Who waits and for how long comes from the loaded run, so the rule of five minutes exists only in
    // the domain (P6). A run is reported as missing to a tourist who is not its member. A member is
    // rewarded by this run only if they solved the hunt at the moment it completed, so a member who
    // solved it earlier with another group sees no award (P9).
    public async Task<GroupHuntRunStateDto> GetRunAsync(Guid runId, Guid touristId)
    {
        var run = await _runRepository.GetByIdAsync(runId);
        if (run is null || !run.Members.Contains(touristId))
        {
            throw new NotFoundException($"Group hunt run {runId} does not exist.");
        }
        var hunt = await _huntReadRepository.GetForRunAsync(run.HuntId)
            ?? throw new NotFoundException($"Group hunt {run.HuntId} does not exist.");
        var award = run.CompletedAt is { } completedAt
            ? await _progressReadRepository.GetXpAwardOfSolutionAtAsync(run.HuntId, touristId, completedAt)
            : null;
        var now = DateTime.UtcNow;

        return new GroupHuntRunStateDto(
            run.Id,
            run.HuntId,
            hunt.Name,
            run.Status,
            run.ActiveStationNumber,
            hunt.Stations.Count,
            run.FormedAt,
            run.CompletedAt,
            run.CompletedAt - run.FormedAt,
            await ToMembersAsync(run, now),
            run.AssignedClues
                .Where(assigned => assigned.TouristId == touristId)
                .Select(assigned => new ClueDto(assigned.Clue.Text, assigned.Clue.Photo))
                .ToList(),
            run.FoundStations
                .Select(found => new FoundStationDto(
                    found.Number,
                    hunt.Stations.Single(station => station.Number == found.Number).Photo,
                    found.FoundAt))
                .ToList(),
            award is null ? null : XpAwardDto.From(award.Amount, award.TotalBefore, award.TotalAfter, award.Coins));
    }

    private async Task<List<RunMemberDto>> ToMembersAsync(GroupHuntRun run, DateTime now)
    {
        var users = await _identityApi.GetUsersByIdsAsync(run.Members.ToList());
        var waiting = run.WaitingArrivals(now);
        return run.Members
            .Select(memberId => new RunMemberDto(
                memberId,
                users.GetValueOrDefault(memberId)?.Email ?? UnknownMemberName,
                run.AssignedClues.Count(assigned => assigned.TouristId == memberId),
                ToSecondsLeft(waiting.SingleOrDefault(arrival => arrival.TouristId == memberId), now)))
            .ToList();
    }

    private static int? ToSecondsLeft(Arrival? arrival, DateTime now)
    {
        return arrival is null ? null : (int)Math.Ceiling(arrival.RemainingAt(now).TotalSeconds);
    }
}

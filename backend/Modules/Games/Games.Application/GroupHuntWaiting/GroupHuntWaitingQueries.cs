using Games.Application.GroupHuntRuns;
using Games.Application.GroupHunts;
using Games.Application.HuntWaitingRooms;
using Identity.Contracts;
using Shared.Domain.Exceptions;

namespace Games.Application.GroupHuntWaiting;

public sealed class GroupHuntWaitingQueries
{
    // Shown for a member whose email Identity does not know.
    private const string UnknownMemberName = "Explorer";

    private readonly IGroupHuntReadRepository _huntReadRepository;
    private readonly IHuntWaitingRoomRepository _roomRepository;
    private readonly IGroupHuntRunReadRepository _runReadRepository;
    private readonly IIdentityApi _identityApi;

    public GroupHuntWaitingQueries(
        IGroupHuntReadRepository huntReadRepository,
        IHuntWaitingRoomRepository roomRepository,
        IGroupHuntRunReadRepository runReadRepository,
        IIdentityApi identityApi)
    {
        _huntReadRepository = huntReadRepository;
        _roomRepository = roomRepository;
        _runReadRepository = runReadRepository;
        _identityApi = identityApi;
    }

    // The waiting count and whether the explorer is counted come from the loaded room, so the rule
    // of two minutes exists only in the domain (P9). A hunt nobody joined has no room yet.
    public async Task<WaitingRoomDto> GetWaitingRoomAsync(Guid huntId, Guid touristId)
    {
        var hunt = await _huntReadRepository.GetForWaitingRoomAsync(huntId)
            ?? throw new NotFoundException($"Group hunt {huntId} does not exist.");
        var room = await _roomRepository.GetByHuntIdAsync(huntId);
        var run = await _runReadRepository.GetLatestWithMemberAsync(huntId, touristId);
        var now = DateTime.UtcNow;

        return new WaitingRoomDto(
            hunt,
            room?.CountWaiting(now) ?? 0,
            room?.IsCounted(touristId, now) ?? false,
            room?.FormationDeadline,
            await ToFormedGroupAsync(run));
    }

    private async Task<FormedGroupDto?> ToFormedGroupAsync(GroupHuntRunDto? run)
    {
        if (run is null)
        {
            return null;
        }

        var users = await _identityApi.GetUsersByIdsAsync(run.MemberIds);
        var members = run.MemberIds
            .Select(memberId => new GroupMemberDto(memberId, users.GetValueOrDefault(memberId)?.Email ?? UnknownMemberName))
            .ToList();
        return new FormedGroupDto(run.Id, run.FormedAt, members);
    }
}

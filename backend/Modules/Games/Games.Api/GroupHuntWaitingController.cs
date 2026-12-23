using Games.Application.Challenges;
using Games.Application.GroupHuntWaiting;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shared.Api;

namespace Games.Api;

[ApiController]
[Route("api/games/group-hunts")]
[Authorize(Roles = "explorer")]
public sealed class GroupHuntWaitingController : ControllerBase
{
    private readonly GroupHuntWaitingService _waitingService;
    private readonly GroupHuntWaitingQueries _waitingQueries;

    public GroupHuntWaitingController(GroupHuntWaitingService waitingService, GroupHuntWaitingQueries waitingQueries)
    {
        _waitingService = waitingService;
        _waitingQueries = waitingQueries;
    }

    [HttpPost("{id:guid}/waiting-room/join")]
    public async Task<ActionResult> Join(Guid id, LocationDto position)
    {
        await _waitingService.JoinAsync(id, User.GetUserId(), position);
        return NoContent();
    }

    [HttpPost("{id:guid}/waiting-room/signal")]
    public async Task<ActionResult> Signal(Guid id, LocationDto position)
    {
        await _waitingService.SignalAsync(id, User.GetUserId(), position);
        return NoContent();
    }

    [HttpPost("{id:guid}/waiting-room/leave")]
    public async Task<ActionResult> Leave(Guid id)
    {
        await _waitingService.LeaveAsync(id, User.GetUserId());
        return NoContent();
    }

    [HttpGet("{id:guid}/waiting-room")]
    public async Task<ActionResult<WaitingRoomDto>> GetWaitingRoom(Guid id)
    {
        return await _waitingQueries.GetWaitingRoomAsync(id, User.GetUserId());
    }
}

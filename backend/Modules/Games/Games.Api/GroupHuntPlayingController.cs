using Games.Application.Challenges;
using Games.Application.GroupHuntPlaying;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shared.Api;

namespace Games.Api;

[ApiController]
[Route("api/games/group-hunt-runs")]
[Authorize(Roles = "explorer")]
public sealed class GroupHuntPlayingController : ControllerBase
{
    private readonly GroupHuntPlayingService _playingService;
    private readonly GroupHuntPlayingQueries _playingQueries;

    public GroupHuntPlayingController(GroupHuntPlayingService playingService, GroupHuntPlayingQueries playingQueries)
    {
        _playingService = playingService;
        _playingQueries = playingQueries;
    }

    [HttpPost("{id:guid}/check-in")]
    public async Task<ActionResult> CheckIn(Guid id, LocationDto position)
    {
        await _playingService.CheckInAsync(id, User.GetUserId(), position);
        return NoContent();
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<GroupHuntRunStateDto>> GetRun(Guid id)
    {
        return await _playingQueries.GetRunAsync(id, User.GetUserId());
    }
}

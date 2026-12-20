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
    private readonly GroupHuntPlayingQueries _playingQueries;

    public GroupHuntPlayingController(GroupHuntPlayingQueries playingQueries)
    {
        _playingQueries = playingQueries;
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<GroupHuntRunStateDto>> GetRun(Guid id)
    {
        return await _playingQueries.GetRunAsync(id, User.GetUserId());
    }
}

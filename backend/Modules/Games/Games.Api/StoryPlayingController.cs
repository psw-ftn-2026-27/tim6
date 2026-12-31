using Games.Application.StoryPlaying;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shared.Api;

namespace Games.Api;

[ApiController]
[Route("api/games/stories")]
[Authorize(Roles = "explorer")]
public sealed class StoryPlayingController : ControllerBase
{
    private readonly StoryPlayingService _playingService;
    private readonly StoryPlayingQueries _playingQueries;

    public StoryPlayingController(StoryPlayingService playingService, StoryPlayingQueries playingQueries)
    {
        _playingService = playingService;
        _playingQueries = playingQueries;
    }

    [HttpGet("available")]
    public async Task<ActionResult<List<AvailableStoryDto>>> GetAvailable()
    {
        return await _playingQueries.GetAvailableAsync(User.GetUserId());
    }

    [HttpGet("{id:guid}/play")]
    public async Task<ActionResult<StoryForPlayingDto>> Get(Guid id, [FromQuery] double? latitude, [FromQuery] double? longitude)
    {
        return await _playingQueries.GetAsync(id, User.GetUserId(), latitude, longitude);
    }

    [HttpPost("{id:guid}/start")]
    public async Task<ActionResult<Guid>> Start(Guid id)
    {
        return await _playingService.StartAsync(id, User.GetUserId());
    }

    [HttpPost("{id:guid}/episodes/{episodeId:guid}/unlock")]
    public async Task<ActionResult> UnlockEpisode(Guid id, Guid episodeId)
    {
        await _playingService.UnlockEpisodeAsync(id, episodeId, User.GetUserId());
        return NoContent();
    }

    [HttpPost("{id:guid}/episodes/{episodeId:guid}/solve")]
    public async Task<ActionResult> SolveEpisode(Guid id, Guid episodeId, SolveEpisodeDto dto)
    {
        await _playingService.SolveEpisodeAsync(id, episodeId, User.GetUserId(), dto);
        return NoContent();
    }
}

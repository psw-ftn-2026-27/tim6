using Games.Application.StoryEpisodeAuthoring;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Games.Api;

[ApiController]
[Route("api/games/stories")]
[Authorize(Roles = "administrator")]
public sealed class StoryEpisodeAuthoringController : ControllerBase
{
    private readonly StoryEpisodeAuthoringService _episodeService;

    public StoryEpisodeAuthoringController(StoryEpisodeAuthoringService episodeService)
    {
        _episodeService = episodeService;
    }

    [HttpPost("{id:guid}/episodes")]
    public async Task<ActionResult<Guid>> AddEpisode(Guid id, EpisodeContentDto dto)
    {
        return await _episodeService.AddEpisodeAsync(id, dto);
    }

    [HttpPut("{id:guid}/episodes/{episodeId:guid}")]
    public async Task<ActionResult> EditEpisode(Guid id, Guid episodeId, EpisodeContentDto dto)
    {
        await _episodeService.EditEpisodeAsync(id, episodeId, dto);
        return NoContent();
    }

    [HttpDelete("{id:guid}/episodes/{episodeId:guid}")]
    public async Task<ActionResult> RemoveEpisode(Guid id, Guid episodeId)
    {
        await _episodeService.RemoveEpisodeAsync(id, episodeId);
        return NoContent();
    }

    [HttpPost("{id:guid}/episodes/{episodeId:guid}/move")]
    public async Task<ActionResult> MoveEpisode(Guid id, Guid episodeId, MoveEpisodeDto dto)
    {
        await _episodeService.MoveEpisodeAsync(id, episodeId, dto);
        return NoContent();
    }
}

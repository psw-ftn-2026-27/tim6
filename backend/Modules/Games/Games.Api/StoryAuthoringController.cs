using Games.Application.StoryAuthoring;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Games.Api;

[ApiController]
[Route("api/games/stories")]
[Authorize(Roles = "administrator")]
public sealed class StoryAuthoringController : ControllerBase
{
    private readonly StoryAuthoringService _authoringService;
    private readonly StoryAuthoringQueries _authoringQueries;

    public StoryAuthoringController(
        StoryAuthoringService authoringService,
        StoryAuthoringQueries authoringQueries)
    {
        _authoringService = authoringService;
        _authoringQueries = authoringQueries;
    }

    [HttpGet]
    public async Task<ActionResult<List<StorySummaryDto>>> GetAll()
    {
        return await _authoringQueries.GetAllAsync();
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<StoryDto>> Get(Guid id)
    {
        return await _authoringQueries.GetAsync(id);
    }

    [HttpPost]
    public async Task<ActionResult<Guid>> Create(StoryDetailsDto dto)
    {
        return await _authoringService.CreateAsync(dto);
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult> EditDetails(Guid id, StoryDetailsDto dto)
    {
        await _authoringService.EditDetailsAsync(id, dto);
        return NoContent();
    }

    [HttpDelete("{id:guid}")]
    public async Task<ActionResult> Delete(Guid id)
    {
        await _authoringService.DeleteAsync(id);
        return NoContent();
    }
}

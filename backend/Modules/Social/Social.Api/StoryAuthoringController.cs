using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shared.Api;
using Social.Application.StoryAuthoring;

namespace Social.Api;

[ApiController]
[Route("api/social/stories")]
[Authorize(Roles = "explorer")]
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

    [HttpPost]
    public async Task<ActionResult<Guid>> Publish(PublishStoryDto dto)
    {
        return await _authoringService.PublishStoryAsync(User.GetUserId(), dto);
    }

    [HttpDelete("{id:guid}")]
    public async Task<ActionResult> Delete(Guid id)
    {
        await _authoringService.DeleteStoryAsync(id, User.GetUserId());
        return NoContent();
    }

    [HttpGet("mine")]
    public async Task<ActionResult<List<MyStoryDto>>> GetMine()
    {
        return await _authoringQueries.GetMyStoriesAsync(User.GetUserId());
    }

    [HttpGet("mine/{id:guid}/insights")]
    public async Task<ActionResult<StoryInsightsDto>> GetInsights(Guid id)
    {
        return await _authoringQueries.GetStoryInsightsAsync(User.GetUserId(), id);
    }

    [HttpGet("reference-options")]
    public async Task<ActionResult<StoryReferenceOptionsDto>> GetReferenceOptions()
    {
        return await _authoringQueries.GetReferenceOptionsAsync(User.GetUserId());
    }
}

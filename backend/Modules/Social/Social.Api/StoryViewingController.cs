using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shared.Api;
using Social.Application.StoryViewing;

namespace Social.Api;

[ApiController]
[Route("api/social/stories")]
[Authorize(Roles = "explorer")]
public sealed class StoryViewingController : ControllerBase
{
    private readonly StoryViewingService _viewingService;
    private readonly StoryViewingQueries _viewingQueries;

    public StoryViewingController(StoryViewingService viewingService, StoryViewingQueries viewingQueries)
    {
        _viewingService = viewingService;
        _viewingQueries = viewingQueries;
    }

    [HttpGet("followed")]
    public async Task<ActionResult<List<FollowedStoryAuthorDto>>> GetFollowed()
    {
        return await _viewingQueries.GetFollowedStoriesAsync(User.GetUserId());
    }

    [HttpGet("users/{userId:guid}")]
    public async Task<ActionResult<List<StoryDto>>> GetUserStories(Guid userId)
    {
        return await _viewingQueries.GetUserStoriesAsync(User.GetUserId(), userId);
    }

    [HttpGet("users/{userId:guid}/highlights")]
    public async Task<ActionResult<List<StoryDto>>> GetUserHighlights(Guid userId)
    {
        return await _viewingQueries.GetUserHighlightsAsync(User.GetUserId(), userId);
    }

    [HttpPost("{id:guid}/views")]
    public async Task<ActionResult> RecordView(Guid id)
    {
        await _viewingService.RecordViewAsync(id, User.GetUserId());
        return NoContent();
    }

    [HttpPost("{id:guid}/like")]
    public async Task<ActionResult> Like(Guid id)
    {
        await _viewingService.LikeStoryAsync(id, User.GetUserId());
        return NoContent();
    }

    [HttpDelete("{id:guid}/like")]
    public async Task<ActionResult> RemoveLike(Guid id)
    {
        await _viewingService.RemoveLikeAsync(id, User.GetUserId());
        return NoContent();
    }
}

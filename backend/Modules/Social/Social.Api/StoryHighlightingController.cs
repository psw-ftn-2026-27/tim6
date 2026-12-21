using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shared.Api;
using Social.Application.StoryHighlighting;

namespace Social.Api;

[ApiController]
[Route("api/social/stories")]
[Authorize(Roles = "explorer")]
public sealed class StoryHighlightingController : ControllerBase
{
    private readonly StoryHighlightingService _highlightingService;

    public StoryHighlightingController(StoryHighlightingService highlightingService)
    {
        _highlightingService = highlightingService;
    }

    [HttpPost("{id:guid}/highlight")]
    public async Task<ActionResult> MarkAsHighlight(Guid id)
    {
        await _highlightingService.MarkAsHighlightAsync(id, User.GetUserId());
        return NoContent();
    }

    [HttpDelete("{id:guid}/highlight")]
    public async Task<ActionResult> RemoveHighlight(Guid id)
    {
        await _highlightingService.RemoveHighlightAsync(id, User.GetUserId());
        return NoContent();
    }
}

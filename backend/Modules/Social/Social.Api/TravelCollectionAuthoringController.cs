using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shared.Api;
using Social.Application.TravelCollectionAuthoring;

namespace Social.Api;

[ApiController]
[Route("api/social/collections")]
[Authorize(Roles = "explorer")]
public sealed class TravelCollectionAuthoringController : ControllerBase
{
    private readonly TravelCollectionAuthoringService _authoringService;
    private readonly TravelCollectionAuthoringQueries _authoringQueries;

    public TravelCollectionAuthoringController(
        TravelCollectionAuthoringService authoringService,
        TravelCollectionAuthoringQueries authoringQueries)
    {
        _authoringService = authoringService;
        _authoringQueries = authoringQueries;
    }

    [HttpGet("mine")]
    public async Task<ActionResult<List<TravelCollectionGroupDto>>> GetMine()
    {
        return await _authoringQueries.GetMyCollectionsAsync(User.GetUserId());
    }

    [HttpGet("tours/{tourId:guid}/stories")]
    public async Task<ActionResult<List<CollectionStoryDto>>> GetStories(Guid tourId)
    {
        return await _authoringQueries.GetCollectionStoriesAsync(User.GetUserId(), tourId);
    }

    [HttpPost]
    public async Task<ActionResult<Guid>> Publish(PublishCollectionDto dto)
    {
        return await _authoringService.PublishCollectionAsync(User.GetUserId(), dto);
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult> Edit(Guid id, EditCollectionDto dto)
    {
        await _authoringService.EditCollectionAsync(id, User.GetUserId(), dto);
        return NoContent();
    }

    [HttpPost("{id:guid}/unpublish")]
    public async Task<ActionResult> Unpublish(Guid id)
    {
        await _authoringService.UnpublishCollectionAsync(id, User.GetUserId());
        return NoContent();
    }

    [HttpPost("{id:guid}/republish")]
    public async Task<ActionResult> Republish(Guid id)
    {
        await _authoringService.RepublishCollectionAsync(id, User.GetUserId());
        return NoContent();
    }
}

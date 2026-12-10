using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shared.Api;
using Shared.Domain;
using Social.Application.TravelCollectionReading;

namespace Social.Api;

[ApiController]
[Route("api/social/collections")]
[Authorize(Roles = "explorer")]
public sealed class TravelCollectionReadingController : ControllerBase
{
    private readonly TravelCollectionReadingQueries _readingQueries;

    public TravelCollectionReadingController(TravelCollectionReadingQueries readingQueries)
    {
        _readingQueries = readingQueries;
    }

    [HttpGet]
    public async Task<ActionResult<PageResult<PublicCollectionDto>>> GetPublic(
        [FromQuery] PublicCollectionFilterDto filter,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20)
    {
        return await _readingQueries.GetPublicCollectionsAsync(filter, page, pageSize);
    }

    [HttpGet("tours")]
    public async Task<ActionResult<List<CollectionTourDto>>> GetAvailableTours()
    {
        return await _readingQueries.GetAvailableToursAsync();
    }

    [HttpGet("{id:guid}/stories")]
    public async Task<ActionResult<PublicCollectionStoriesDto>> GetStories(Guid id)
    {
        return await _readingQueries.GetPublicCollectionStoriesAsync(User.GetUserId(), id);
    }
}

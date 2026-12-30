using Exploration.Application.TourBrowsing;
using Exploration.Application.Tours;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shared.Domain;

namespace Exploration.Api;

[ApiController]
[Route("api/exploration/tours")]
[Authorize]
public sealed class TourBrowsingController : ControllerBase
{
    private readonly TourBrowsingService _browsingService;
    private readonly TourBrowsingQueries _browsingQueries;

    public TourBrowsingController(TourBrowsingService browsingService, TourBrowsingQueries browsingQueries)
    {
        _browsingService = browsingService;
        _browsingQueries = browsingQueries;
    }

    [HttpGet("published")]
    public async Task<ActionResult<PageResult<TourDto>>> GetPublished([FromQuery] int page = 1, [FromQuery] int pageSize = 20)
    {
        return await _browsingQueries.GetPublishedAsync(page, pageSize);
    }

    [HttpGet("published/by-location")]
    public async Task<ActionResult<PageResult<TourNearLocationDto>>> SearchByLocation(
        [FromQuery] LocationSearchDto search,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20)
    {
        return await _browsingQueries.SearchByLocationAsync(search, page, pageSize);
    }

    [HttpPost("location-searches")]
    public async Task<ActionResult<Guid>> RecordSearch(RecordLocationSearchDto dto)
    {
        return await _browsingService.RecordSearchAsync(dto);
    }

    [HttpGet("{id:guid}/preview")]
    public async Task<ActionResult<TourPreviewDto>> GetPreview(Guid id)
    {
        return await _browsingQueries.GetPreviewAsync(id);
    }

    [HttpGet("{id:guid}/reviews/summary")]
    public async Task<ActionResult<TourReviewSummaryDto>> GetReviewSummary(Guid id)
    {
        return await _browsingQueries.GetReviewSummaryAsync(id);
    }

    [HttpGet("{id:guid}/reviews")]
    public async Task<ActionResult<PageResult<PublicTourReviewDto>>> GetReviews(
        Guid id,
        [FromQuery] TourReviewSort sort = TourReviewSort.Newest,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10)
    {
        return await _browsingQueries.GetReviewsAsync(id, sort, page, pageSize);
    }
}

using Exploration.Application.TourReviewing;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shared.Api;

namespace Exploration.Api;

[ApiController]
[Route("api/exploration/tour-reviews")]
[Authorize(Roles = "explorer")]
public sealed class TourReviewingController : ControllerBase
{
    private readonly TourReviewingService _reviewingService;
    private readonly TourReviewingQueries _reviewingQueries;

    public TourReviewingController(
        TourReviewingService reviewingService,
        TourReviewingQueries reviewingQueries)
    {
        _reviewingService = reviewingService;
        _reviewingQueries = reviewingQueries;
    }

    [HttpGet("mine/{tourId:guid}")]
    public async Task<ActionResult<MyReviewStateDto>> GetMyReviewState(Guid tourId)
    {
        return await _reviewingQueries.GetMyReviewStateAsync(User.GetUserId(), tourId);
    }

    [HttpPost("mine/{tourId:guid}")]
    public async Task<ActionResult> Write(Guid tourId, SaveTourReviewDto dto)
    {
        await _reviewingService.WriteAsync(User.GetUserId(), tourId, dto);
        return NoContent();
    }

    [HttpPut("mine/{tourId:guid}")]
    public async Task<ActionResult> Edit(Guid tourId, SaveTourReviewDto dto)
    {
        await _reviewingService.EditAsync(User.GetUserId(), tourId, dto);
        return NoContent();
    }
}

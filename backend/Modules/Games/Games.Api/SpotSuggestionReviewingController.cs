using Games.Application.SpotSuggestionReviewing;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shared.Domain;

namespace Games.Api;

[ApiController]
[Route("api/games/spot-suggestions")]
[Authorize(Roles = "administrator")]
public sealed class SpotSuggestionReviewingController : ControllerBase
{
    private readonly SpotSuggestionReviewingService _reviewingService;
    private readonly SpotSuggestionReviewingQueries _reviewingQueries;

    public SpotSuggestionReviewingController(
        SpotSuggestionReviewingService reviewingService,
        SpotSuggestionReviewingQueries reviewingQueries)
    {
        _reviewingService = reviewingService;
        _reviewingQueries = reviewingQueries;
    }

    [HttpGet]
    public async Task<ActionResult<PageResult<SpotSuggestionSummaryDto>>> GetSuggestions(
        [FromQuery] SpotSuggestionSearchDto search)
    {
        return await _reviewingQueries.GetSuggestionsAsync(search);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<SpotSuggestionDetailDto>> GetSuggestion(Guid id)
    {
        return await _reviewingQueries.GetSuggestionAsync(id);
    }

    [HttpPost("{id:guid}/approve")]
    public async Task<ActionResult> Approve(Guid id)
    {
        await _reviewingService.ApproveAsync(id);
        return NoContent();
    }

    [HttpPost("{id:guid}/reject")]
    public async Task<ActionResult> Reject(Guid id, RejectSpotSuggestionDto rejection)
    {
        await _reviewingService.RejectAsync(id, rejection);
        return NoContent();
    }
}

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shared.Api;
using Social.Application.CompanionRecommendations;

namespace Social.Api;

[ApiController]
[Route("api/social/companion-recommendations")]
[Authorize]
public sealed class CompanionRecommendationsController : ControllerBase
{
    private readonly CompanionRecommendationsService _recommendationsService;
    private readonly CompanionRecommendationsQueries _recommendationsQueries;

    public CompanionRecommendationsController(
        CompanionRecommendationsService recommendationsService,
        CompanionRecommendationsQueries recommendationsQueries)
    {
        _recommendationsService = recommendationsService;
        _recommendationsQueries = recommendationsQueries;
    }

    [HttpGet]
    public async Task<ActionResult<List<CompanionRecommendationDto>>> GetRecommendations()
    {
        return await _recommendationsQueries.GetRecommendationsAsync(User.GetUserId());
    }

    [HttpPost("{dismissedUserId:guid}/dismiss")]
    public async Task<ActionResult> DismissRecommendation(Guid dismissedUserId)
    {
        await _recommendationsService.DismissRecommendationAsync(User.GetUserId(), dismissedUserId);
        return NoContent();
    }
}

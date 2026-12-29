using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shared.Api;
using Social.Application.AudienceAnalytics;

namespace Social.Api;

[ApiController]
[Route("api/social/audiences")]
[Authorize(Roles = "explorer")]
public sealed class AudienceAnalyticsController : ControllerBase
{
    private readonly AudienceAnalyticsQueries _analyticsQueries;

    public AudienceAnalyticsController(AudienceAnalyticsQueries analyticsQueries)
    {
        _analyticsQueries = analyticsQueries;
    }

    [HttpGet("overview")]
    public async Task<ActionResult<AudienceOverviewDto>> GetMyAudience()
    {
        return await _analyticsQueries.GetMyAudienceAsync(User.GetUserId());
    }
}

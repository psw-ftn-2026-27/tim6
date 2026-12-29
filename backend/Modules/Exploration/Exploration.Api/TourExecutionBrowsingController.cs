using Exploration.Application.TourExecutionBrowsing;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shared.Api;

namespace Exploration.Api;

[ApiController]
[Route("api/exploration/tour-executions")]
[Authorize(Roles = "explorer")]
public sealed class TourExecutionBrowsingController : ControllerBase
{
    private readonly TourExecutionBrowsingQueries _browsingQueries;

    public TourExecutionBrowsingController(TourExecutionBrowsingQueries browsingQueries)
    {
        _browsingQueries = browsingQueries;
    }

    [HttpGet("latest/{tourId:guid}")]
    public async Task<ActionResult<Guid?>> GetLatestId(Guid tourId)
    {
        return await _browsingQueries.GetLatestIdAsync(User.GetUserId(), tourId);
    }

    [HttpGet("{executionId:guid}")]
    public async Task<ActionResult<TourExecutionDetailsDto>> GetDetails(Guid executionId)
    {
        return await _browsingQueries.GetDetailsAsync(User.GetUserId(), executionId);
    }
}

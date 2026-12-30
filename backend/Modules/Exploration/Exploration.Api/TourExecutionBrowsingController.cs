using Exploration.Application.TourExecutionBrowsing;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shared.Api;
using Shared.Domain;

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

    [HttpGet("mine")]
    public async Task<ActionResult<PageResult<MyExecutionDto>>> GetMyExecutions([FromQuery] int page = 1, [FromQuery] int pageSize = 20)
    {
        return await _browsingQueries.GetMyExecutionsAsync(User.GetUserId(), page, pageSize);
    }

    [HttpGet("mine/statistics")]
    public async Task<ActionResult<ExecutionStatisticsDto>> GetStatistics()
    {
        return await _browsingQueries.GetStatisticsAsync(User.GetUserId());
    }

    [HttpGet("{executionId:guid}")]
    public async Task<ActionResult<TourExecutionDetailsDto>> GetDetails(Guid executionId)
    {
        return await _browsingQueries.GetDetailsAsync(User.GetUserId(), executionId);
    }
}

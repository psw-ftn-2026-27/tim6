using Games.Application.StoryStatistics;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Games.Api;

[ApiController]
[Route("api/games/stories")]
[Authorize(Roles = "administrator")]
public sealed class StoryStatisticsController : ControllerBase
{
    private readonly StoryStatisticsQueries _statisticsQueries;

    public StoryStatisticsController(StoryStatisticsQueries statisticsQueries)
    {
        _statisticsQueries = statisticsQueries;
    }

    [HttpGet("{id:guid}/statistics")]
    public async Task<ActionResult<StoryStatisticsDto>> Get(Guid id)
    {
        return await _statisticsQueries.GetAsync(id);
    }
}

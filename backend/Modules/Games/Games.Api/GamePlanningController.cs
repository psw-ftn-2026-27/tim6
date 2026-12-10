using Games.Application.GamePlanning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shared.Api;

namespace Games.Api;

[ApiController]
[Route("api/games/game-plan")]
[Authorize(Roles = "explorer")]
public sealed class GamePlanningController : ControllerBase
{
    private readonly GamePlanningQueries _planningQueries;

    public GamePlanningController(GamePlanningQueries planningQueries)
    {
        _planningQueries = planningQueries;
    }

    [HttpGet("suggestion")]
    public async Task<ActionResult<PlanSuggestionDto>> GetSuggestion([FromQuery] PlanSuggestionQuery query)
    {
        return await _planningQueries.GetPlanSuggestionAsync(User.GetUserId(), query);
    }
}

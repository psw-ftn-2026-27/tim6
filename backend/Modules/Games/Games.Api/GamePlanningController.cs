using Games.Application.GamePlanning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shared.Api;
using Shared.Domain;

namespace Games.Api;

[ApiController]
[Route("api/games/game-plan")]
[Authorize(Roles = "explorer")]
public sealed class GamePlanningController : ControllerBase
{
    private readonly GamePlanningService _planningService;
    private readonly GamePlanningQueries _planningQueries;

    public GamePlanningController(GamePlanningService planningService, GamePlanningQueries planningQueries)
    {
        _planningService = planningService;
        _planningQueries = planningQueries;
    }

    [HttpGet("suggestion")]
    public async Task<ActionResult<PlanSuggestionDto>> GetSuggestion([FromQuery] PlanSuggestionQuery query)
    {
        return await _planningQueries.GetPlanSuggestionAsync(User.GetUserId(), query);
    }

    // No content when the explorer has no active plan.
    [HttpGet("active")]
    public async Task<ActionResult<ActivePlanDto?>> GetActive()
    {
        return await _planningQueries.GetActivePlanAsync(User.GetUserId());
    }

    // No content when the explorer has not ended a plan yet.
    [HttpGet("last-outcome")]
    public async Task<ActionResult<EndedPlanDto?>> GetLastOutcome()
    {
        return await _planningQueries.GetLastPlanOutcomeAsync(User.GetUserId());
    }

    [HttpGet("history")]
    public async Task<ActionResult<PageResult<EndedPlanDto>>> GetHistory(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20)
    {
        return await _planningQueries.GetPlanHistoryAsync(User.GetUserId(), page, pageSize);
    }

    [HttpPost]
    public async Task<ActionResult<Guid>> Start(PlanSuggestionQuery plan)
    {
        return await _planningService.StartAsync(User.GetUserId(), plan);
    }

    [HttpPost("active/abandon")]
    public async Task<ActionResult> Abandon()
    {
        await _planningService.AbandonAsync(User.GetUserId());
        return NoContent();
    }
}

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shared.Api;
using Social.Application.TripScheduling;

namespace Social.Api;

[ApiController]
[Route("api/social/trips/{tripId:guid}/schedule")]
[Authorize(Roles = "explorer")]
public sealed class TripSchedulingController : ControllerBase
{
    private readonly TripSchedulingService _schedulingService;
    private readonly TripSchedulingQueries _schedulingQueries;

    public TripSchedulingController(
        TripSchedulingService schedulingService,
        TripSchedulingQueries schedulingQueries)
    {
        _schedulingService = schedulingService;
        _schedulingQueries = schedulingQueries;
    }

    [HttpGet]
    public async Task<ActionResult<TripScheduleDto>> GetSchedule(Guid tripId)
    {
        return await _schedulingQueries.GetScheduleAsync(tripId, User.GetUserId());
    }

    [HttpPost("activities")]
    public async Task<ActionResult> ScheduleActivity(Guid tripId, ScheduleActivityDto dto)
    {
        await _schedulingService.ScheduleActivityAsync(tripId, User.GetUserId(), dto);
        return NoContent();
    }

    [HttpPut("activities/{proposalId:guid}")]
    public async Task<ActionResult> MoveActivity(Guid tripId, Guid proposalId, MoveActivityDto dto)
    {
        await _schedulingService.MoveActivityAsync(tripId, proposalId, User.GetUserId(), dto);
        return NoContent();
    }

    [HttpDelete("activities/{proposalId:guid}")]
    public async Task<ActionResult> RemoveActivity(Guid tripId, Guid proposalId)
    {
        await _schedulingService.RemoveActivityAsync(tripId, proposalId, User.GetUserId());
        return NoContent();
    }
}

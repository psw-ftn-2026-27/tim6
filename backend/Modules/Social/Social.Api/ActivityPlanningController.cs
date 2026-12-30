using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shared.Api;
using Social.Application.ActivityPlanning;

namespace Social.Api;

[ApiController]
[Route("api/social/trips/{tripId:guid}")]
[Authorize(Roles = "explorer")]
public sealed class ActivityPlanningController : ControllerBase
{
    private readonly ActivityPlanningService _planningService;
    private readonly ActivityPlanningQueries _planningQueries;

    public ActivityPlanningController(
        ActivityPlanningService planningService,
        ActivityPlanningQueries planningQueries)
    {
        _planningService = planningService;
        _planningQueries = planningQueries;
    }

    [HttpGet("available-tours")]
    public async Task<ActionResult<List<AvailableTourDto>>> GetAvailableTours(Guid tripId)
    {
        return await _planningQueries.GetAvailableToursAsync(tripId, User.GetUserId());
    }

    [HttpGet("proposals")]
    public async Task<ActionResult<List<ActivityProposalDto>>> GetProposals(Guid tripId)
    {
        return await _planningQueries.GetProposalsAsync(tripId, User.GetUserId());
    }

    [HttpPost("proposals/tour")]
    public async Task<ActionResult<Guid>> ProposeTour(Guid tripId, ProposeTourDto dto)
    {
        return await _planningService.ProposeTourAsync(tripId, User.GetUserId(), dto);
    }

    [HttpPost("proposals/location")]
    public async Task<ActionResult<Guid>> ProposeLocation(Guid tripId, ProposeLocationDto dto)
    {
        return await _planningService.ProposeLocationAsync(tripId, User.GetUserId(), dto);
    }

    [HttpPost("proposals/{proposalId:guid}/vote")]
    public async Task<ActionResult> Vote(Guid tripId, Guid proposalId)
    {
        await _planningService.VoteAsync(tripId, proposalId, User.GetUserId());
        return NoContent();
    }

    [HttpDelete("proposals/{proposalId:guid}/vote")]
    public async Task<ActionResult> WithdrawVote(Guid tripId, Guid proposalId)
    {
        await _planningService.WithdrawVoteAsync(tripId, proposalId, User.GetUserId());
        return NoContent();
    }
}

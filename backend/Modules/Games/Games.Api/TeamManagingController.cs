using Games.Application.TeamManaging;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shared.Api;

namespace Games.Api;

[ApiController]
[Route("api/games/teams")]
[Authorize(Roles = "explorer")]
public sealed class TeamManagingController : ControllerBase
{
    private readonly TeamManagingService _managingService;
    private readonly TeamManagingQueries _managingQueries;

    public TeamManagingController(TeamManagingService managingService, TeamManagingQueries managingQueries)
    {
        _managingService = managingService;
        _managingQueries = managingQueries;
    }

    [HttpGet("mine")]
    public async Task<ActionResult<List<TeamSummaryDto>>> GetMyTeams()
    {
        return await _managingQueries.GetMyTeamsAsync(User.GetUserId());
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<TeamDto>> GetTeam(Guid id)
    {
        return await _managingQueries.GetTeamAsync(id, User.GetUserId());
    }

    [HttpPut("{id:guid}/name")]
    public async Task<ActionResult> Rename(Guid id, RenameTeamDto rename)
    {
        await _managingService.RenameAsync(id, User.GetUserId(), rename);
        return NoContent();
    }

    [HttpPost("{id:guid}/leave")]
    public async Task<ActionResult> Leave(Guid id)
    {
        await _managingService.LeaveAsync(id, User.GetUserId());
        return NoContent();
    }
}

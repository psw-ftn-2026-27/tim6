using Games.Application.TeamForming;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shared.Api;

namespace Games.Api;

[ApiController]
[Route("api/games/group-hunt-runs")]
[Authorize(Roles = "explorer")]
public sealed class TeamFormingController : ControllerBase
{
    private readonly TeamFormingService _formingService;
    private readonly TeamFormingQueries _formingQueries;

    public TeamFormingController(TeamFormingService formingService, TeamFormingQueries formingQueries)
    {
        _formingService = formingService;
        _formingQueries = formingQueries;
    }

    [HttpGet("{id:guid}/team-offer")]
    public async Task<ActionResult<TeamOfferDto>> GetTeamOffer(Guid id)
    {
        return await _formingQueries.GetTeamOfferAsync(id, User.GetUserId());
    }

    [HttpPost("{id:guid}/team-offer/accept")]
    public async Task<ActionResult> Accept(Guid id)
    {
        await _formingService.AcceptAsync(id, User.GetUserId());
        return NoContent();
    }
}

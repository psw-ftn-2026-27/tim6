using Games.Application.TeamInviting;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shared.Api;

namespace Games.Api;

[ApiController]
[Route("api/games/teams")]
[Authorize(Roles = "explorer")]
public sealed class TeamInvitingController : ControllerBase
{
    private readonly TeamInvitingService _invitingService;
    private readonly TeamInvitingQueries _invitingQueries;

    public TeamInvitingController(TeamInvitingService invitingService, TeamInvitingQueries invitingQueries)
    {
        _invitingService = invitingService;
        _invitingQueries = invitingQueries;
    }

    [HttpGet("{id:guid}/invitable-hunts")]
    public async Task<ActionResult<List<InvitableHuntDto>>> GetInvitableHunts(Guid id)
    {
        return await _invitingQueries.GetInvitableHuntsAsync(id, User.GetUserId());
    }

    [HttpGet("{id:guid}/invitation")]
    public async Task<ActionResult<TeamInvitationStateDto>> GetInvitation(Guid id)
    {
        return await _invitingQueries.GetInvitationAsync(id, User.GetUserId());
    }

    [HttpPost("{id:guid}/invitation")]
    public async Task<ActionResult> Invite(Guid id, InviteTeamDto invite)
    {
        await _invitingService.InviteAsync(id, User.GetUserId(), invite);
        return NoContent();
    }

    [HttpPost("invitations/{invitationId:guid}/accept")]
    public async Task<ActionResult> Accept(Guid invitationId)
    {
        await _invitingService.AcceptAsync(invitationId, User.GetUserId());
        return NoContent();
    }

    [HttpPost("invitations/{invitationId:guid}/decline")]
    public async Task<ActionResult> Decline(Guid invitationId)
    {
        await _invitingService.DeclineAsync(invitationId, User.GetUserId());
        return NoContent();
    }
}

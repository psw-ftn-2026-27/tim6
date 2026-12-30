using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shared.Api;
using Social.Application.TripInvitations;

namespace Social.Api;

[ApiController]
[Route("api/social/trips")]
[Authorize(Roles = "explorer")]
public sealed class TripInvitationsController : ControllerBase
{
    private readonly TripInvitationsService _invitationsService;
    private readonly TripInvitationsQueries _invitationsQueries;

    public TripInvitationsController(
        TripInvitationsService invitationsService,
        TripInvitationsQueries invitationsQueries)
    {
        _invitationsService = invitationsService;
        _invitationsQueries = invitationsQueries;
    }

    [HttpGet("{id:guid}/invitations")]
    public async Task<ActionResult<List<TripInvitationDto>>> GetPendingInvitations(Guid id)
    {
        return await _invitationsQueries.GetPendingInvitationsAsync(id, User.GetUserId());
    }

    [HttpPost("{id:guid}/invitations")]
    public async Task<ActionResult> Invite(Guid id, InviteFriendsDto dto)
    {
        await _invitationsService.InviteAsync(id, User.GetUserId(), dto);
        return NoContent();
    }
}

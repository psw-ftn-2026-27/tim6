using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shared.Api;
using Social.Application.TripMembership;

namespace Social.Api;

[ApiController]
[Route("api/social/trips")]
[Authorize(Roles = "explorer")]
public sealed class TripMembershipController : ControllerBase
{
    private readonly TripMembershipService _membershipService;
    private readonly TripMembershipQueries _membershipQueries;

    public TripMembershipController(
        TripMembershipService membershipService,
        TripMembershipQueries membershipQueries)
    {
        _membershipService = membershipService;
        _membershipQueries = membershipQueries;
    }

    [HttpGet("invitations")]
    public async Task<ActionResult<List<ReceivedTripInvitationDto>>> GetMyInvitations()
    {
        return await _membershipQueries.GetMyInvitationsAsync(User.GetUserId());
    }

    [HttpPost("{id:guid}/invitation/accept")]
    public async Task<ActionResult> AcceptInvitation(Guid id)
    {
        await _membershipService.AcceptInvitationAsync(id, User.GetUserId());
        return NoContent();
    }

    [HttpPost("{id:guid}/invitation/decline")]
    public async Task<ActionResult> DeclineInvitation(Guid id)
    {
        await _membershipService.DeclineInvitationAsync(id, User.GetUserId());
        return NoContent();
    }

    [HttpDelete("{id:guid}/membership")]
    public async Task<ActionResult> Leave(Guid id)
    {
        await _membershipService.LeaveAsync(id, User.GetUserId());
        return NoContent();
    }
}

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shared.Api;
using Social.Application.AudienceMembership;

namespace Social.Api;

[ApiController]
[Route("api/social/audiences")]
[Authorize(Roles = "explorer")]
public sealed class AudienceMembershipController : ControllerBase
{
    private readonly AudienceMembershipService _membershipService;
    private readonly AudienceMembershipQueries _membershipQueries;

    public AudienceMembershipController(
        AudienceMembershipService membershipService,
        AudienceMembershipQueries membershipQueries)
    {
        _membershipService = membershipService;
        _membershipQueries = membershipQueries;
    }

    [HttpGet("offers")]
    public async Task<ActionResult<List<AudienceOfferDto>>> GetMyOffers()
    {
        return await _membershipQueries.GetMyOffersAsync(User.GetUserId());
    }

    [HttpGet("mine")]
    public async Task<ActionResult<List<MyAudienceDto>>> GetMyAudiences()
    {
        return await _membershipQueries.GetMyAudiencesAsync(User.GetUserId());
    }

    [HttpPost("{authorId:guid}/join")]
    public async Task<ActionResult> Join(Guid authorId)
    {
        await _membershipService.JoinAsync(User.GetUserId(), authorId);
        return NoContent();
    }

    [HttpPost("{authorId:guid}/decline")]
    public async Task<ActionResult> Decline(Guid authorId)
    {
        await _membershipService.DeclineAsync(User.GetUserId(), authorId);
        return NoContent();
    }

    [HttpPost("{authorId:guid}/leave")]
    public async Task<ActionResult> Leave(Guid authorId)
    {
        await _membershipService.LeaveAsync(User.GetUserId(), authorId);
        return NoContent();
    }
}

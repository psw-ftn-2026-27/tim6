using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shared.Api;
using Shared.Domain;
using Social.Application.Following;

namespace Social.Api;

[ApiController]
[Route("api/social/follows")]
[Authorize]
public sealed class FollowingController : ControllerBase
{
    private readonly FollowingService _followingService;
    private readonly FollowingQueries _followingQueries;

    public FollowingController(FollowingService followingService, FollowingQueries followingQueries)
    {
        _followingService = followingService;
        _followingQueries = followingQueries;
    }

    [HttpPost("users/{recipientId:guid}/requests")]
    public async Task<ActionResult> SendFollowRequest(Guid recipientId)
    {
        await _followingService.SendFollowRequestAsync(User.GetUserId(), recipientId);
        return NoContent();
    }

    [HttpDelete("requests/{requestId:guid}")]
    public async Task<ActionResult> CancelFollowRequest(Guid requestId)
    {
        await _followingService.CancelFollowRequestAsync(User.GetUserId(), requestId);
        return NoContent();
    }

    [HttpDelete("following/{followedUserId:guid}")]
    public async Task<ActionResult> UnfollowUser(Guid followedUserId)
    {
        await _followingService.UnfollowUserAsync(User.GetUserId(), followedUserId);
        return NoContent();
    }

    [HttpGet("users/{otherUserId:guid}/status")]
    public async Task<ActionResult<FollowStatusDto>> GetFollowStatus(Guid otherUserId)
    {
        return await _followingQueries.GetFollowStatusAsync(User.GetUserId(), otherUserId);
    }

    [HttpGet("users/{otherUserId:guid}")]
    public async Task<ActionResult<FollowableUserDto>> GetUser(Guid otherUserId)
    {
        return await _followingQueries.GetUserAsync(User.GetUserId(), otherUserId);
    }

    [HttpGet("users/search")]
    public async Task<ActionResult<PageResult<FollowableUserDto>>> SearchUsers(
        [FromQuery] string searchTerm, [FromQuery] int page = 1, [FromQuery] int pageSize = 20)
    {
        return await _followingQueries.SearchUsersAsync(User.GetUserId(), searchTerm, page, pageSize);
    }

    [HttpGet("requests/sent")]
    public async Task<ActionResult<List<SentFollowRequestDto>>> GetSentFollowRequests()
    {
        return await _followingQueries.GetSentRequestsAsync(User.GetUserId());
    }

    [HttpGet("following")]
    public async Task<ActionResult<List<FollowedUserDto>>> GetFollowedUsers()
    {
        return await _followingQueries.GetFollowedUsersAsync(User.GetUserId());
    }

    [HttpPost("requests/{requestId:guid}/accept")]
    public async Task<ActionResult> AcceptFollowRequest(Guid requestId)
    {
        await _followingService.AcceptFollowRequestAsync(User.GetUserId(), requestId);
        return NoContent();
    }

    [HttpPost("requests/{requestId:guid}/reject")]
    public async Task<ActionResult> RejectFollowRequest(Guid requestId)
    {
        await _followingService.RejectFollowRequestAsync(User.GetUserId(), requestId);
        return NoContent();
    }

    [HttpDelete("followers/{followerId:guid}")]
    public async Task<ActionResult> RemoveFollower(Guid followerId)
    {
        await _followingService.RemoveFollowerAsync(User.GetUserId(), followerId);
        return NoContent();
    }

    [HttpGet("requests/received")]
    public async Task<ActionResult<List<ReceivedFollowRequestDto>>> GetReceivedFollowRequests()
    {
        return await _followingQueries.GetReceivedRequestsAsync(User.GetUserId());
    }

    [HttpGet("followers")]
    public async Task<ActionResult<List<FollowerDto>>> GetFollowers()
    {
        return await _followingQueries.GetFollowersAsync(User.GetUserId());
    }
}

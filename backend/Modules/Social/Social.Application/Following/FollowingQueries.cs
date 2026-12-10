using Identity.Contracts;
using Shared.Domain;
using Shared.Domain.Exceptions;

namespace Social.Application.Following;

public sealed class FollowingQueries
{
    private readonly IFollowReadRepository _followReadRepository;
    private readonly IIdentityApi _identityApi;

    public FollowingQueries(IFollowReadRepository followReadRepository, IIdentityApi identityApi)
    {
        _followReadRepository = followReadRepository;
        _identityApi = identityApi;
    }

    public async Task<FollowStatusDto> GetFollowStatusAsync(Guid userId, Guid otherUserId)
    {
        return new FollowStatusDto(await _followReadRepository.GetFollowStatusAsync(userId, otherUserId));
    }

    public async Task<FollowableUserDto> GetUserAsync(Guid userId, Guid otherUserId)
    {
        var user = await _identityApi.GetUserByIdAsync(otherUserId)
            ?? throw new NotFoundException($"User {otherUserId} does not exist.");
        var status = await _followReadRepository.GetFollowStatusAsync(userId, otherUserId);
        return new FollowableUserDto(user.UserId, user.Email, status);
    }

    public async Task<PageResult<FollowableUserDto>> SearchUsersAsync(
        Guid userId, string searchTerm, int page, int pageSize)
    {
        var result = await _identityApi.SearchUsersAsync(searchTerm, Math.Max(page, 1), Math.Clamp(pageSize, 1, 100));
        var otherUsers = result.Items.Where(user => user.UserId != userId).ToList();
        var statuses = await _followReadRepository.GetFollowStatusesAsync(
            userId, otherUsers.Select(user => user.UserId).ToList());
        return new PageResult<FollowableUserDto>(
            otherUsers.Select(user => new FollowableUserDto(user.UserId, user.Email, statuses[user.UserId])).ToList(),
            result.TotalCount - (result.Items.Count - otherUsers.Count));
    }

    public async Task<List<SentFollowRequestDto>> GetSentRequestsAsync(Guid userId)
    {
        var requests = await _followReadRepository.GetSentRequestsAsync(userId);
        var users = await _identityApi.GetUsersByIdsAsync(requests.Select(request => request.RecipientId));
        return requests.Select(request => request with
        {
            Email = users.TryGetValue(request.RecipientId, out var user) ? user.Email : null
        }).ToList();
    }

    public async Task<List<FollowedUserDto>> GetFollowedUsersAsync(Guid userId)
    {
        var followedUsers = await _followReadRepository.GetFollowedUsersAsync(userId);
        var users = await _identityApi.GetUsersByIdsAsync(followedUsers.Select(followed => followed.UserId));
        return followedUsers.Select(followed => followed with
        {
            Email = users.TryGetValue(followed.UserId, out var user) ? user.Email : null
        }).ToList();
    }

    public async Task<List<ReceivedFollowRequestDto>> GetReceivedRequestsAsync(Guid userId)
    {
        var requests = await _followReadRepository.GetReceivedRequestsAsync(userId);
        var users = await _identityApi.GetUsersByIdsAsync(requests.Select(request => request.SenderId));
        return requests.Select(request => request with
        {
            Email = users.TryGetValue(request.SenderId, out var user) ? user.Email : null
        }).ToList();
    }

    public async Task<List<FollowerDto>> GetFollowersAsync(Guid userId)
    {
        var followers = await _followReadRepository.GetFollowersAsync(userId);
        var users = await _identityApi.GetUsersByIdsAsync(followers.Select(follower => follower.UserId));
        return followers.Select(follower => follower with
        {
            Email = users.TryGetValue(follower.UserId, out var user) ? user.Email : null
        }).ToList();
    }
}

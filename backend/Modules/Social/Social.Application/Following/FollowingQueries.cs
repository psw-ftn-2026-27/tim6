using Identity.Contracts;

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

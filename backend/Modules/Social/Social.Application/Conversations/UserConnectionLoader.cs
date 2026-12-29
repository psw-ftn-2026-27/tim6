using Social.Application.Audiences;
using Social.Application.Clubs;
using Social.Application.Following;
using Social.Domain.Clubs;
using Social.Domain.Conversations;

namespace Social.Application.Conversations;

// The one place the facts about users' connections are loaded. Sending, editing, search and the
// conversation view need the same step. The number of queries does not depend on the number of users.
public sealed class UserConnectionLoader
{
    private readonly IFollowReadRepository _followReadRepository;
    private readonly IClubReadRepository _clubReadRepository;
    private readonly IAudienceMembershipReadRepository _audienceReadRepository;

    public UserConnectionLoader(
        IFollowReadRepository followReadRepository,
        IClubReadRepository clubReadRepository,
        IAudienceMembershipReadRepository audienceReadRepository)
    {
        _followReadRepository = followReadRepository;
        _clubReadRepository = clubReadRepository;
        _audienceReadRepository = audienceReadRepository;
    }

    public async Task<UserConnection> LoadAsync(Guid userId, Guid otherUserId)
    {
        var connections = await LoadAsync(userId, [otherUserId]);
        return connections[otherUserId];
    }

    public async Task<Dictionary<Guid, UserConnection>> LoadAsync(Guid userId, List<Guid> otherUserIds)
    {
        var followedUsers = await _followReadRepository.GetFollowedUsersAsync(userId);
        var followers = await _followReadRepository.GetFollowersAsync(userId);
        var clubs = await _clubReadRepository.GetClubsOfMemberAsync(userId);
        var audienceUserIds = await _audienceReadRepository.GetUserIdsInSharedAudienceAsync(userId, otherUserIds);

        var followedIds = followedUsers.Select(followed => followed.UserId).ToHashSet();
        var followerIds = followers.Select(follower => follower.UserId).ToHashSet();
        // The user is a member of their own clubs, but is not connected with themselves.
        var clubMemberIds = clubs
            .Where(club => club.Status == ClubStatus.Active)
            .SelectMany(club => club.MemberIds)
            .Where(memberId => memberId != userId)
            .ToHashSet();

        return otherUserIds.Distinct().ToDictionary(
            otherUserId => otherUserId,
            otherUserId => new UserConnection(
                followedIds.Contains(otherUserId),
                followerIds.Contains(otherUserId),
                clubMemberIds.Contains(otherUserId),
                audienceUserIds.Contains(otherUserId)));
    }
}

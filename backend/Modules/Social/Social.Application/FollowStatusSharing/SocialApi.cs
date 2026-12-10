using Social.Contracts;

namespace Social.Application.FollowStatusSharing;

public sealed class SocialApi : ISocialApi
{
    private readonly FollowStatusSharingQueries _followStatusSharingQueries;

    public SocialApi(FollowStatusSharingQueries followStatusSharingQueries)
    {
        _followStatusSharingQueries = followStatusSharingQueries;
    }

    public Task<Dictionary<Guid, FollowState>> GetFollowStatusesAsync(Guid userId, IEnumerable<Guid> otherUserIds)
    {
        return _followStatusSharingQueries.GetFollowStatusesAsync(userId, otherUserIds);
    }
}

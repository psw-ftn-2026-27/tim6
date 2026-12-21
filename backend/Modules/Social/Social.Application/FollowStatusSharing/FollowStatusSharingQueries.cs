using Social.Application.Following;
using Social.Contracts;
using Social.Domain.Following;

namespace Social.Application.FollowStatusSharing;

public sealed class FollowStatusSharingQueries
{
    private readonly IFollowReadRepository _followReadRepository;

    public FollowStatusSharingQueries(IFollowReadRepository followReadRepository)
    {
        _followReadRepository = followReadRepository;
    }

    public async Task<Dictionary<Guid, FollowState>> GetFollowStatusesAsync(Guid userId, IEnumerable<Guid> otherUserIds)
    {
        var statuses = await _followReadRepository.GetFollowStatusesAsync(userId, otherUserIds.ToList());

        return statuses.ToDictionary(entry => entry.Key, entry => ToFollowState(entry.Value));
    }

    private static FollowState ToFollowState(FollowStatus status)
    {
        return status switch
        {
            FollowStatus.Following => FollowState.Following,
            FollowStatus.Pending => FollowState.RequestSent,
            _ => FollowState.NotFollowing
        };
    }
}

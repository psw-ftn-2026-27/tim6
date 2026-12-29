using Social.Application.TripReading;
using Social.Contracts;

namespace Social.Application.FollowStatusSharing;

public sealed class SocialApi : ISocialApi
{
    private readonly FollowStatusSharingQueries _followStatusSharingQueries;
    private readonly TripReadingQueries _tripReadingQueries;

    public SocialApi(FollowStatusSharingQueries followStatusSharingQueries, TripReadingQueries tripReadingQueries)
    {
        _followStatusSharingQueries = followStatusSharingQueries;
        _tripReadingQueries = tripReadingQueries;
    }

    public Task<Dictionary<Guid, FollowState>> GetFollowStatusesAsync(Guid userId, IEnumerable<Guid> otherUserIds)
    {
        return _followStatusSharingQueries.GetFollowStatusesAsync(userId, otherUserIds);
    }

    public Task<List<Guid>> GetTripCompanionsAsync(Guid userId, DateOnly date)
    {
        return _tripReadingQueries.GetTripCompanionsAsync(userId, date);
    }
}

namespace Social.Contracts;

public interface ISocialApi
{
    /// <summary>
    /// One entry per distinct ID in <paramref name="otherUserIds"/>; an unknown user is NotFollowing.
    /// The caller leaves <paramref name="userId"/> itself out of the list.
    /// </summary>
    Task<Dictionary<Guid, FollowState>> GetFollowStatusesAsync(Guid userId, IEnumerable<Guid> otherUserIds);

    /// <summary>
    /// Distinct IDs of the other members, including the organizer, of the user's trips that last on
    /// <paramref name="date"/>; both the start and the end date count. Pending invitees are left out.
    /// Empty when the user has no such trip.
    /// </summary>
    Task<List<Guid>> GetTripCompanionsAsync(Guid userId, DateOnly date);
}

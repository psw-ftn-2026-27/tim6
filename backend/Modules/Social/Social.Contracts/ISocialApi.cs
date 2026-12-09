namespace Social.Contracts;

public interface ISocialApi
{
    /// <summary>
    /// One entry per distinct ID in <paramref name="otherUserIds"/>; an unknown user is NotFollowing.
    /// The caller leaves <paramref name="userId"/> itself out of the list.
    /// </summary>
    Task<Dictionary<Guid, FollowState>> GetFollowStatusesAsync(Guid userId, IEnumerable<Guid> otherUserIds);
}

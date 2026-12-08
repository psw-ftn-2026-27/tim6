namespace Social.Domain.DismissedRecommendations;

/// <summary>
/// The people <see cref="CompanionRecommender"/> must leave out of a user's recommendations: those the user
/// already follows, those the user has sent a pending follow request to, and those the user has dismissed.
/// </summary>
public sealed record RecommendationExclusions(
    List<Guid> FollowedUserIds,
    List<Guid> PendingRequestRecipientIds,
    List<Guid> DismissedUserIds)
{
    public IEnumerable<Guid> UserIds => FollowedUserIds.Concat(PendingRequestRecipientIds).Concat(DismissedUserIds);
}

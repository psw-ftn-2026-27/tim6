using Social.Domain.Clubs;

namespace Social.Domain.DismissedRecommendations;

public sealed class CompanionRecommender
{
    private const int MaxRecommendations = 10;

    public List<CompanionRecommendation> Recommend(
        Guid userId,
        List<ClubMembers> clubs,
        List<Guid> followedUserIds,
        List<Guid> pendingRequestRecipientIds,
        List<Guid> dismissedUserIds)
    {
        var excludedUserIds = new HashSet<Guid>(followedUserIds.Concat(pendingRequestRecipientIds).Concat(dismissedUserIds))
        {
            userId
        };

        return clubs
            .Where(club => club.Status == ClubStatus.Active && club.MemberIds.Contains(userId))
            .SelectMany(club => club.MemberIds.Distinct().Select(memberId => (MemberId: memberId, ClubName: club.Name)))
            .Where(membership => !excludedUserIds.Contains(membership.MemberId))
            .GroupBy(membership => membership.MemberId)
            .Select(group => new CompanionRecommendation(
                group.Key, group.Select(membership => membership.ClubName).ToList()))
            .OrderByDescending(recommendation => recommendation.SharedClubNames.Count)
            .ThenBy(recommendation => recommendation.UserId)
            .Take(MaxRecommendations)
            .ToList();
    }
}

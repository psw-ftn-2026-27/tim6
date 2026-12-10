using Social.Domain.Clubs;

namespace Social.Domain.DismissedRecommendations;

public sealed class CompanionRecommender
{
    private const int MaxRecommendations = 10;
    private const int MinSharedTags = 2;

    public List<CompanionRecommendation> RecommendCompanions(
        Guid userId,
        List<CompletedTour> userTours,
        Dictionary<Guid, List<CompletedTour>> candidateTours,
        List<ClubMembers> clubs,
        RecommendationExclusions exclusions)
    {
        var byTags = RecommendByTags(userId, userTours, candidateTours, exclusions);
        return byTags.Count > 0 ? byTags : Recommend(userId, clubs, exclusions);
    }

    public List<CompanionRecommendation> RecommendByTags(
        Guid userId,
        List<CompletedTour> userTours,
        Dictionary<Guid, List<CompletedTour>> candidateTours,
        RecommendationExclusions exclusions)
    {
        var excludedUserIds = ExcludedUserIds(userId, exclusions);
        var userTags = DistinctTagsOf(userTours);

        return candidateTours
            .Where(candidate => !excludedUserIds.Contains(candidate.Key))
            .Select(candidate => (
                UserId: candidate.Key,
                Tags: candidate.Value.SelectMany(tour => tour.Tags).ToHashSet()))
            .Select(candidate => new CompanionRecommendation(
                candidate.UserId,
                RecommendationSource.Tags,
                userTags.Where(tag => candidate.Tags.Contains(tag)).Select(tag => tag.Text).ToList(),
                []))
            .Where(recommendation => recommendation.SharedTags.Count >= MinSharedTags)
            .OrderByDescending(recommendation => recommendation.SharedTags.Count)
            .ThenBy(recommendation => recommendation.UserId)
            .Take(MaxRecommendations)
            .ToList();
    }

    public List<CompanionRecommendation> Recommend(
        Guid userId,
        List<ClubMembers> clubs,
        RecommendationExclusions exclusions)
    {
        var excludedUserIds = ExcludedUserIds(userId, exclusions);

        return clubs
            .Where(club => club.Status == ClubStatus.Active && club.MemberIds.Contains(userId))
            .SelectMany(club => club.MemberIds.Distinct().Select(memberId => (MemberId: memberId, ClubName: club.Name)))
            .Where(membership => !excludedUserIds.Contains(membership.MemberId))
            .GroupBy(membership => membership.MemberId)
            .Select(group => new CompanionRecommendation(
                group.Key,
                RecommendationSource.Clubs,
                [],
                group.Select(membership => membership.ClubName).ToList()))
            .OrderByDescending(recommendation => recommendation.SharedClubNames.Count)
            .ThenBy(recommendation => recommendation.UserId)
            .Take(MaxRecommendations)
            .ToList();
    }

    private static List<Tag> DistinctTagsOf(List<CompletedTour> tours)
    {
        return tours
            .SelectMany(tour => tour.Tags)
            .GroupBy(tag => tag)
            .Select(forms => forms.OrderBy(tag => tag.Text, StringComparer.Ordinal).First())
            .OrderBy(tag => tag.Text, StringComparer.Ordinal)
            .ToList();
    }

    private static HashSet<Guid> ExcludedUserIds(Guid userId, RecommendationExclusions exclusions)
    {
        return new HashSet<Guid>(exclusions.UserIds)
        {
            userId
        };
    }
}

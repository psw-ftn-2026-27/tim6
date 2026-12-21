namespace Social.Domain.DismissedRecommendations;

public sealed record CompanionRecommendation(
    Guid UserId,
    RecommendationSource Source,
    List<string> SharedTags,
    List<string> SharedClubNames);

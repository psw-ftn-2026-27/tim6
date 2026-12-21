using Social.Domain.DismissedRecommendations;

namespace Social.Application.CompanionRecommendations;

public sealed record CompanionRecommendationDto(
    Guid UserId,
    string? Email,
    RecommendationSource Source,
    List<string> SharedTags,
    List<string> SharedClubNames,
    LatestExperienceDto? LatestExperience);

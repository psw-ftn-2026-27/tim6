namespace Social.Application.CompanionRecommendations;

public sealed record CompanionRecommendationsDto(
    bool HasCompletedTours,
    List<CompanionRecommendationDto> Recommendations);

namespace Social.Application.CompanionRecommendations;

public sealed record CompanionRecommendationDto(Guid UserId, string? Email, List<string> SharedClubNames);

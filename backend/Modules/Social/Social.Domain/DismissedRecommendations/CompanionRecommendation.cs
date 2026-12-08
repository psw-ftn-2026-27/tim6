namespace Social.Domain.DismissedRecommendations;

public sealed record CompanionRecommendation(Guid UserId, List<string> SharedClubNames);

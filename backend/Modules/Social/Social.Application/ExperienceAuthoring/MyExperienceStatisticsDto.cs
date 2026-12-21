namespace Social.Application.ExperienceAuthoring;

public sealed record MyExperienceStatisticsDto(
    int ExperienceCount,
    int MomentCount,
    double? AverageRating,
    string? HighestRatedTourName,
    List<RatingCountDto> RatingDistribution);

namespace Social.Domain.Experiences;

public sealed record ExperienceStatistics(
    int ExperienceCount,
    int MomentCount,
    double? AverageRating,
    string? HighestRatedTourName,
    List<RatingCount> RatingDistribution);

namespace Exploration.Application.TourExecutionBrowsing;

public sealed record ExecutionStatisticsDto(
    int CompletedTourCount,
    int AbandonedTourCount,
    double? CompletionPercentage,
    double TotalKilometers,
    double? AverageCompletedDurationInSeconds,
    List<string> FavoriteTags);

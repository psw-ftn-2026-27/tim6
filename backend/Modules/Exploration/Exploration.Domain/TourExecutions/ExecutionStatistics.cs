namespace Exploration.Domain.TourExecutions;

public sealed record ExecutionStatistics(
    int CompletedTourCount,
    int AbandonedTourCount,
    double? CompletionPercentage,
    double TotalKilometers,
    TimeSpan? AverageCompletedDuration,
    List<string> FavoriteTags);

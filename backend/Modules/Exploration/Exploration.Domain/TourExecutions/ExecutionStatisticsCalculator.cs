using Exploration.Domain.RecordedPositions;
using Exploration.Domain.Tours;

namespace Exploration.Domain.TourExecutions;

public sealed class ExecutionStatisticsCalculator
{
    private const int MaxFavoriteTagCount = 3;
    private const double MetersPerKilometer = 1_000;

    private readonly PathDistanceCalculator _distanceCalculator;

    public ExecutionStatisticsCalculator(PathDistanceCalculator distanceCalculator)
    {
        _distanceCalculator = distanceCalculator;
    }

    public ExecutionStatistics Calculate(
        IReadOnlyList<TourExecution> executions,
        IReadOnlyList<Tour> tours,
        IReadOnlyList<RecordedPosition> positions,
        DateTime now)
    {
        var executionsByTour = executions.GroupBy(execution => execution.TourId).ToList();
        var completedTourIds = executionsByTour
            .Where(tourExecutions => tourExecutions.Any(execution => execution.Status == TourExecutionStatus.Completed))
            .Select(tourExecutions => tourExecutions.Key)
            .ToList();
        var abandonedTourCount = executionsByTour
            .Count(tourExecutions => tourExecutions.All(execution => execution.Status == TourExecutionStatus.Abandoned));

        return new ExecutionStatistics(
            completedTourIds.Count,
            abandonedTourCount,
            CalculateCompletionPercentage(completedTourIds.Count, abandonedTourCount),
            SumKilometers(positions),
            AverageCompletedDuration(executions, now),
            FindFavoriteTags(tours.Where(tour => completedTourIds.Contains(tour.Id))));
    }

    private static double? CalculateCompletionPercentage(int completedTourCount, int abandonedTourCount)
    {
        var finishedTourCount = completedTourCount + abandonedTourCount;
        return finishedTourCount == 0 ? null : 100.0 * completedTourCount / finishedTourCount;
    }

    private double SumKilometers(IReadOnlyList<RecordedPosition> positions)
    {
        var meters = positions
            .GroupBy(position => position.ExecutionId)
            .Sum(path => _distanceCalculator.Calculate(path.ToList()) ?? 0);
        return meters / MetersPerKilometer;
    }

    private static TimeSpan? AverageCompletedDuration(IReadOnlyList<TourExecution> executions, DateTime now)
    {
        var durations = executions
            .Where(execution => execution.Status == TourExecutionStatus.Completed)
            .Select(execution => execution.GetDuration(now))
            .ToList();
        return durations.Count == 0 ? null : TimeSpan.FromSeconds(durations.Average(duration => duration.TotalSeconds));
    }

    private static List<string> FindFavoriteTags(IEnumerable<Tour> completedTours)
    {
        return completedTours
            .SelectMany(tour => tour.Tags.Distinct(StringComparer.OrdinalIgnoreCase))
            .GroupBy(tag => tag, StringComparer.OrdinalIgnoreCase)
            .OrderByDescending(forms => forms.Count())
            .ThenBy(forms => forms.Key, StringComparer.InvariantCultureIgnoreCase)
            .Take(MaxFavoriteTagCount)
            .Select(forms => forms.Order(StringComparer.Ordinal).First())
            .ToList();
    }
}

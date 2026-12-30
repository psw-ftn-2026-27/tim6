using Exploration.Domain.RecordedPositions;
using Exploration.Domain.TourExecutions;
using Exploration.Domain.Tours;
using FluentAssertions;
using Shared.Tests;
using Xunit;

namespace Exploration.Tests.Unit.TourExecutions;

public class ExecutionStatisticsCalculatorTests
{
    private const double KilometersPerDegreeOfLatitude = 111.19493;

    private readonly ExecutionStatisticsCalculator _statisticsCalculator = new(new PathDistanceCalculator());

    private static Tour CreateTour(params string[] tags) =>
        new(WellKnownUsers.SecondExplorer, "Šetnja centrom", "Kratak opis gradske šetnje.", TourDifficulty.Easy, [.. tags], new RecommendedGroupSize(2, 6));

    private static TourExecution CreateActiveExecution(Tour tour) =>
        new(WellKnownUsers.Explorer, tour.Id, new Location(45.2530, 19.8620));

    private static TourExecution CreateAbandonedExecution(Tour tour)
    {
        var execution = CreateActiveExecution(tour);
        execution.Abandon();
        return execution;
    }

    private static TourExecution CreateCompletedExecution(Tour tour)
    {
        var execution = CreateActiveExecution(tour);
        execution.Complete();
        return execution;
    }

    private static TourExecution CreateExecutionActiveForHours(Tour tour, int hours)
    {
        var execution = CreateAbandonedExecution(tour);
        execution.Resume(DateTime.UtcNow.AddHours(-hours), true);
        return execution;
    }

    private static RecordedPosition CreatePosition(TourExecution execution, double latitude, int secondsFromStart, int segment) =>
        new(execution.Id, new Location(latitude, 19.86), execution.StartedAt.AddSeconds(secondsFromStart), segment);

    [Fact]
    public void Tour_completed_several_times_counts_as_one_completed_tour()
    {
        var tour = CreateTour("grad");
        var executions = new[] { CreateCompletedExecution(tour), CreateCompletedExecution(tour) };

        var statistics = _statisticsCalculator.Calculate(executions, [tour], [], DateTime.UtcNow);

        statistics.CompletedTourCount.Should().Be(1);
    }

    [Fact]
    public void Abandoned_tour_counts_once_and_only_while_it_is_neither_completed_nor_active_in_another_session()
    {
        var abandonedTwice = CreateTour("grad");
        var completedLater = CreateTour("grad");
        var activeAgain = CreateTour("grad");
        var executions = new[]
        {
            CreateAbandonedExecution(abandonedTwice),
            CreateAbandonedExecution(abandonedTwice),
            CreateAbandonedExecution(completedLater),
            CreateCompletedExecution(completedLater),
            CreateAbandonedExecution(activeAgain),
            CreateActiveExecution(activeAgain)
        };

        var statistics = _statisticsCalculator.Calculate(executions, [abandonedTwice, completedLater, activeAgain], [], DateTime.UtcNow);

        statistics.AbandonedTourCount.Should().Be(1);
    }

    [Fact]
    public void Completion_percentage_is_the_share_of_completed_tours_among_completed_and_abandoned_ones()
    {
        var completed = CreateTour("grad");
        var abandoned = CreateTour("grad");
        var active = CreateTour("grad");
        var executions = new[]
        {
            CreateCompletedExecution(completed),
            CreateCompletedExecution(completed),
            CreateAbandonedExecution(abandoned),
            CreateActiveExecution(active)
        };

        var statistics = _statisticsCalculator.Calculate(executions, [completed, abandoned, active], [], DateTime.UtcNow);

        statistics.CompletionPercentage.Should().Be(50);
    }

    [Fact]
    public void There_is_no_completion_percentage_without_completed_and_abandoned_tours()
    {
        var tour = CreateTour("grad");

        var statistics = _statisticsCalculator.Calculate([CreateActiveExecution(tour)], [tour], [], DateTime.UtcNow);

        statistics.CompletionPercentage.Should().BeNull();
    }

    [Fact]
    public void Kilometers_are_the_sum_of_distances_within_segments_of_completed_abandoned_and_active_sessions()
    {
        var tour = CreateTour("grad");
        var completed = CreateCompletedExecution(tour);
        var abandoned = CreateAbandonedExecution(tour);
        var active = CreateActiveExecution(tour);
        var positions = new[]
        {
            CreatePosition(completed, 45.00, 0, 1),
            CreatePosition(completed, 45.01, 10, 1),
            CreatePosition(completed, 45.10, 20, 2),
            CreatePosition(completed, 45.12, 30, 2),
            CreatePosition(abandoned, 45.30, 0, 1),
            CreatePosition(abandoned, 45.34, 10, 1),
            CreatePosition(active, 45.50, 0, 1),
            CreatePosition(active, 45.58, 10, 1)
        };

        var statistics = _statisticsCalculator.Calculate([completed, abandoned, active], [tour], positions, DateTime.UtcNow);

        statistics.TotalKilometers.Should().BeApproximately(0.15 * KilometersPerDegreeOfLatitude, 0.001);
    }

    [Fact]
    public void Average_duration_covers_only_completed_sessions()
    {
        var tour = CreateTour("grad");
        var shorter = CreateExecutionActiveForHours(tour, 1);
        shorter.Complete();
        var longer = CreateExecutionActiveForHours(tour, 3);
        longer.Complete();
        var abandoned = CreateExecutionActiveForHours(tour, 10);
        abandoned.Abandon();
        var active = CreateExecutionActiveForHours(tour, 20);

        var statistics = _statisticsCalculator.Calculate([shorter, longer, abandoned, active], [tour], [], DateTime.UtcNow);

        statistics.AverageCompletedDuration.Should().BeCloseTo(TimeSpan.FromHours(2), TimeSpan.FromMinutes(1));
    }

    [Fact]
    public void There_is_no_average_duration_without_completed_sessions()
    {
        var tour = CreateTour("grad");

        var statistics = _statisticsCalculator.Calculate([CreateAbandonedExecution(tour)], [tour], [], DateTime.UtcNow);

        statistics.AverageCompletedDuration.Should().BeNull();
    }

    [Fact]
    public void Favorite_tags_are_the_three_most_frequent_on_completed_tours_and_alphabetical_when_equally_frequent()
    {
        var first = CreateTour("vino", "selo", "priroda");
        var second = CreateTour("vino", "hrana", "grad");
        var abandoned = CreateTour("selo", "priroda");
        var executions = new[] { CreateCompletedExecution(first), CreateCompletedExecution(second), CreateAbandonedExecution(abandoned) };

        var statistics = _statisticsCalculator.Calculate(executions, [first, second, abandoned], [], DateTime.UtcNow);

        statistics.FavoriteTags.Should().Equal("vino", "grad", "hrana");
    }

    [Fact]
    public void Tour_completed_several_times_counts_once_toward_favorite_tags()
    {
        var repeated = CreateTour("grad");
        var first = CreateTour("priroda");
        var second = CreateTour("priroda");
        var executions = new[]
        {
            CreateCompletedExecution(repeated),
            CreateCompletedExecution(repeated),
            CreateCompletedExecution(repeated),
            CreateCompletedExecution(first),
            CreateCompletedExecution(second)
        };

        var statistics = _statisticsCalculator.Calculate(executions, [repeated, first, second], [], DateTime.UtcNow);

        statistics.FavoriteTags.Should().Equal("priroda", "grad");
    }

    [Fact]
    public void Tags_that_differ_only_in_letter_case_count_as_one_favorite_tag()
    {
        var first = CreateTour("Priroda");
        var second = CreateTour("priroda");
        var third = CreateTour("grad");
        var executions = new[] { CreateCompletedExecution(first), CreateCompletedExecution(second), CreateCompletedExecution(third) };

        var statistics = _statisticsCalculator.Calculate(executions, [first, second, third], [], DateTime.UtcNow);

        statistics.FavoriteTags.Should().Equal("Priroda", "grad");
    }
}

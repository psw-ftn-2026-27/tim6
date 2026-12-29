using Exploration.Domain.RecordedPositions;
using Exploration.Domain.Tours;
using FluentAssertions;
using Xunit;

namespace Exploration.Tests.Unit.RecordedPositions;

public class PathDistanceCalculatorTests
{
    private const double MetersPerDegreeOfLatitude = 111_194.93;

    private static readonly DateTime StartTime = new(2026, 12, 1, 10, 0, 0, DateTimeKind.Utc);

    private readonly PathDistanceCalculator _distanceCalculator = new();

    [Fact]
    public void Distance_is_the_sum_between_consecutive_positions_by_recording_time_even_when_they_arrive_shuffled()
    {
        var executionId = Guid.NewGuid();
        var first = new RecordedPosition(executionId, new Location(45.00, 19.86), StartTime, 1);
        var second = new RecordedPosition(executionId, new Location(45.03, 19.86), StartTime.AddSeconds(10), 1);
        var third = new RecordedPosition(executionId, new Location(45.01, 19.86), StartTime.AddSeconds(20), 1);

        var distance = _distanceCalculator.Calculate([second, first, third]);

        distance.Should().BeApproximately(0.05 * MetersPerDegreeOfLatitude, 0.1);
    }

    [Fact]
    public void Distance_leaves_out_the_part_between_the_last_position_of_a_segment_and_the_first_of_the_next()
    {
        var executionId = Guid.NewGuid();
        var start = new RecordedPosition(executionId, new Location(45.00, 19.86), StartTime, 1);
        var abandonment = new RecordedPosition(executionId, new Location(45.01, 19.86), StartTime.AddSeconds(10), 1);
        var resumption = new RecordedPosition(executionId, new Location(45.05, 19.86), StartTime.AddSeconds(20), 2);
        var end = new RecordedPosition(executionId, new Location(45.07, 19.86), StartTime.AddSeconds(30), 2);

        var distance = _distanceCalculator.Calculate([start, abandonment, resumption, end]);

        distance.Should().BeApproximately(0.03 * MetersPerDegreeOfLatitude, 0.1);
    }

    [Fact]
    public void Path_without_recorded_positions_has_no_distance()
    {
        var distance = _distanceCalculator.Calculate([]);

        distance.Should().BeNull();
    }
}

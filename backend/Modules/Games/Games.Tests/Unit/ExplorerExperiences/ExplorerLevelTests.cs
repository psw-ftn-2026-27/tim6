using FluentAssertions;
using Games.Domain.ExplorerExperiences;
using Xunit;

namespace Games.Tests.Unit.ExplorerExperiences;

public class ExplorerLevelTests
{
    [Theory]
    [InlineData(0, 1, "Newcomer", 0, 100)]
    [InlineData(99, 1, "Newcomer", 0, 100)]
    [InlineData(100, 2, "Wanderer", 100, 250)]
    [InlineData(3199, 9, "Voyager", 2500, 3200)]
    [InlineData(3200, 10, "Legend", 3200, null)]
    [InlineData(10000, 10, "Legend", 3200, null)]
    public void Level_and_title_follow_the_thresholds_and_the_highest_level_has_no_next_one(int totalXp,
        int expectedNumber, string expectedTitle, int expectedThreshold, int? expectedNextThreshold)
    {
        var level = ExplorerLevel.FromTotalXp(totalXp);

        level.Number.Should().Be(expectedNumber);
        level.Title.Should().Be(expectedTitle);
        level.Threshold.Should().Be(expectedThreshold);
        level.NextThreshold.Should().Be(expectedNextThreshold);
    }
}

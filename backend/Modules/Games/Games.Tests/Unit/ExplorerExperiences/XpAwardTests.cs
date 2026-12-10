using FluentAssertions;
using Games.Domain.ExplorerExperiences;
using Xunit;

namespace Games.Tests.Unit.ExplorerExperiences;

public class XpAwardTests
{
    [Theory]
    [InlineData(90, 110, true)]
    [InlineData(110, 130, false)]
    public void Award_raised_the_level_only_when_the_total_after_it_crossed_a_threshold(int totalBefore,
        int totalAfter, bool expectedRaisedLevel)
    {
        var award = new XpAward(totalAfter - totalBefore, totalBefore, totalAfter);

        var raisedLevel = award.RaisedLevel();

        raisedLevel.Should().Be(expectedRaisedLevel);
    }
}

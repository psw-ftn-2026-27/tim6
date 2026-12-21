using FluentAssertions;
using Games.Domain.Challenges;
using Games.Domain.GamePlanning;
using Shared.Domain.Exceptions;
using Xunit;

namespace Games.Tests.Unit.GamePlanning;

public class PlanRequestTests
{
    [Theory]
    [InlineData(15)]
    [InlineData(480)]
    public void Plan_can_take_from_15_to_480_minutes(int availableMinutes)
    {
        var request = CreateRequest(availableMinutes, [ChallengeTheme.Calm]);

        request.AvailableMinutes.Should().Be(availableMinutes);
    }

    [Theory]
    [InlineData(14)]
    [InlineData(481)]
    public void Plan_shorter_than_15_or_longer_than_480_minutes_is_rejected(int availableMinutes)
    {
        var create = () => CreateRequest(availableMinutes, [ChallengeTheme.Calm]);

        create.Should().Throw<DomainException>();
    }

    [Fact]
    public void Plan_without_a_theme_is_rejected()
    {
        var create = () => CreateRequest(60, []);

        create.Should().Throw<DomainException>();
    }

    private static PlanRequest CreateRequest(int availableMinutes, List<ChallengeTheme> themes)
    {
        return new PlanRequest(new Location(45.25, 19.84), new Location(45.25, 19.86), availableMinutes, themes);
    }
}

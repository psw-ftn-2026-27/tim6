using FluentAssertions;
using Games.Domain.Challenges;
using Shared.Domain.Exceptions;
using Xunit;

namespace Games.Tests.Unit.Challenges;

public class ThemeAndDurationTests
{
    [Theory]
    [InlineData(0)]
    [InlineData(181)]
    public void Duration_outside_one_to_one_hundred_eighty_minutes_is_rejected(int durationInMinutes)
    {
        var creation = () => new ThemeAndDuration(ChallengeTheme.Calm, durationInMinutes);

        creation.Should().Throw<DomainException>();
    }

    [Theory]
    [InlineData(1)]
    [InlineData(180)]
    public void Duration_of_one_or_one_hundred_eighty_minutes_is_accepted(int durationInMinutes)
    {
        var themeAndDuration = new ThemeAndDuration(ChallengeTheme.Calm, durationInMinutes);

        themeAndDuration.DurationInMinutes.Should().Be(durationInMinutes);
    }

    [Fact]
    public void Theme_other_than_the_four_themes_is_rejected()
    {
        var creation = () => new ThemeAndDuration((ChallengeTheme)4, 45);

        creation.Should().Throw<DomainException>();
    }
}

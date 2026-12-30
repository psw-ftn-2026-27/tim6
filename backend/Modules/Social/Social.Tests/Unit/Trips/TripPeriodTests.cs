using FluentAssertions;
using Shared.Domain.Exceptions;
using Social.Domain.Trips;
using Xunit;

namespace Social.Tests.Unit.Trips;

public class TripPeriodTests
{
    [Fact]
    public void Period_cannot_end_before_it_starts()
    {
        var creation = () => new TripPeriod(new DateOnly(2031, 5, 4), new DateOnly(2031, 5, 3));

        creation.Should().Throw<DomainException>();
    }

    [Fact]
    public void Period_can_last_thirty_days_with_the_first_and_the_last_day_included()
    {
        var creation = () => new TripPeriod(new DateOnly(2031, 5, 10), new DateOnly(2031, 6, 8));

        creation.Should().NotThrow();
    }

    [Fact]
    public void Period_cannot_last_thirty_one_days()
    {
        var creation = () => new TripPeriod(new DateOnly(2031, 5, 10), new DateOnly(2031, 6, 9));

        creation.Should().Throw<DomainException>();
    }
}

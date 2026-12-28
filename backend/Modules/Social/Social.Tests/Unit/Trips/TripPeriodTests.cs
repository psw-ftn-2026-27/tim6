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
}

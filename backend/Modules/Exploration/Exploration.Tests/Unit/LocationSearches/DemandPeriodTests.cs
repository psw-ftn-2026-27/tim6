using Exploration.Domain.LocationSearches;
using FluentAssertions;
using Shared.Domain.Exceptions;
using Xunit;

namespace Exploration.Tests.Unit.LocationSearches;

public class DemandPeriodTests
{
    [Fact]
    public void Period_cannot_start_after_it_ends()
    {
        var creation = () => new DemandPeriod(new DateOnly(2026, 12, 10), new DateOnly(2026, 12, 9));

        creation.Should().Throw<DomainException>();
    }

    [Fact]
    public void Period_can_last_one_year()
    {
        var creation = () => new DemandPeriod(new DateOnly(2026, 1, 1), new DateOnly(2027, 1, 1));

        creation.Should().NotThrow();
    }

    [Fact]
    public void Period_cannot_be_longer_than_one_year()
    {
        var creation = () => new DemandPeriod(new DateOnly(2026, 1, 1), new DateOnly(2027, 1, 2));

        creation.Should().Throw<DomainException>();
    }
}

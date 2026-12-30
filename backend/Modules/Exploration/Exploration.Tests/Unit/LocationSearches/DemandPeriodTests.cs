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
}

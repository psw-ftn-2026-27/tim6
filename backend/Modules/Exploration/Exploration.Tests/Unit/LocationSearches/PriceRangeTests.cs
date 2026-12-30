using Exploration.Domain.LocationSearches;
using FluentAssertions;
using Shared.Domain.Exceptions;
using Xunit;

namespace Exploration.Tests.Unit.LocationSearches;

public class PriceRangeTests
{
    [Theory]
    [InlineData(500, 100)]
    [InlineData(-1, 100)]
    [InlineData(0, -1)]
    [InlineData(-1, null)]
    [InlineData(null, -1)]
    public void Price_range_cannot_have_a_minimum_above_its_maximum_or_a_negative_bound(int? minimum, int? maximum)
    {
        var creation = () => new PriceRange(minimum, maximum);

        creation.Should().Throw<DomainException>();
    }
}

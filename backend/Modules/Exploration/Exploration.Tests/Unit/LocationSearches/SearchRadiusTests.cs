using Exploration.Domain.LocationSearches;
using FluentAssertions;
using Shared.Domain.Exceptions;
using Xunit;

namespace Exploration.Tests.Unit.LocationSearches;

public class SearchRadiusTests
{
    [Theory]
    [InlineData(1)]
    [InlineData(5)]
    [InlineData(10)]
    public void Search_radius_can_be_1_5_or_10_km(int kilometers)
    {
        var radius = new SearchRadius(kilometers);

        radius.Kilometers.Should().Be(kilometers);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(2)]
    [InlineData(15)]
    [InlineData(-5)]
    public void Search_radius_cannot_be_any_other_distance(int kilometers)
    {
        var creation = () => new SearchRadius(kilometers);

        creation.Should().Throw<DomainException>();
    }
}

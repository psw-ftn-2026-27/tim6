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

    [Theory]
    [InlineData(1)]
    [InlineData(5)]
    [InlineData(10)]
    public void Place_exactly_on_the_edge_of_the_search_circle_is_inside_it(int kilometers)
    {
        var radius = new SearchRadius(kilometers);

        var covered = radius.Covers(kilometers * 1000);

        covered.Should().BeTrue();
    }

    [Theory]
    [InlineData(1)]
    [InlineData(5)]
    [InlineData(10)]
    public void Place_one_meter_beyond_the_edge_of_the_search_circle_is_outside_it(int kilometers)
    {
        var radius = new SearchRadius(kilometers);

        var covered = radius.Covers(kilometers * 1000 + 1);

        covered.Should().BeFalse();
    }
}

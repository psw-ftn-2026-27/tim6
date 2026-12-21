using FluentAssertions;
using Games.Domain.Challenges;
using Games.Domain.GamePlanning;
using Xunit;

namespace Games.Tests.Unit.GamePlanning;

public class RouteTests
{
    // One degree of latitude on the sphere that distances are measured on.
    private const double MetersPerDegree = 111_194.93;

    [Theory]
    [InlineData(499.9, true)]
    [InlineData(500.1, false)]
    public void Location_is_near_the_route_up_to_500_m_from_it(double meters, bool isNear)
    {
        var route = new Route(new Location(45.25, 19.84), new Location(45.25, 19.86));

        var result = route.IsNear(new Location(45.25 + meters / MetersPerDegree, 19.85));

        result.Should().Be(isNear);
    }

    [Theory]
    [InlineData(19.839)]
    [InlineData(19.861)]
    public void Location_that_projects_outside_the_route_is_not_near_it(double longitude)
    {
        var route = new Route(new Location(45.25, 19.84), new Location(45.25, 19.86));

        var result = route.IsNear(new Location(45.25, longitude));

        result.Should().BeFalse();
    }

    [Theory]
    [InlineData(499.9, true)]
    [InlineData(-499.9, true)]
    [InlineData(500.1, false)]
    public void Location_is_near_a_route_that_ends_at_its_start_up_to_500_m_from_that_point(double meters, bool isNear)
    {
        var route = new Route(new Location(45.25, 19.84), new Location(45.25, 19.84));

        var result = route.IsNear(new Location(45.25 + meters / MetersPerDegree, 19.84));

        result.Should().Be(isNear);
    }
}

using Exploration.Domain.LocationSearches;
using Exploration.Domain.Tours;
using FluentAssertions;
using Xunit;

namespace Exploration.Tests.Unit.LocationSearches;

public class DemandZoneTests
{
    [Fact]
    public void Nearby_searches_in_the_same_square_belong_to_the_same_zone()
    {
        var zone = new DemandZone(new Location(45.2480, 19.8530));

        var nearbyZone = new DemandZone(new Location(45.2490, 19.8540));

        nearbyZone.Should().Be(zone);
    }

    [Fact]
    public void Searches_on_two_sides_of_a_row_boundary_belong_to_different_zones()
    {
        var zone = new DemandZone(new Location(45.2480, 19.8530));

        var zoneAbove = new DemandZone(new Location(zone.North + 0.00001, 19.8530));

        zoneAbove.Should().NotBe(zone);
    }

    [Fact]
    public void Searches_on_two_sides_of_a_column_boundary_belong_to_different_zones()
    {
        var zone = new DemandZone(new Location(45.2480, 19.8530));

        var zoneToTheEast = new DemandZone(new Location(45.2480, zone.East + 0.00001));

        zoneToTheEast.Should().NotBe(zone);
    }

    [Fact]
    public void Zone_center_lies_in_the_middle_of_its_square_and_not_in_a_corner()
    {
        var zone = new DemandZone(new Location(45.2480, 19.8530));

        var center = zone.Center();

        center.Should().Be(new Location((zone.South + zone.North) / 2, (zone.West + zone.East) / 2));
    }
}

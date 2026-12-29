using FluentAssertions;
using Shared.Domain.Exceptions;
using Social.Domain.ActivityProposals;
using Xunit;

namespace Social.Tests.Unit.ActivityProposals;

public class ProposedLocationTests
{
    [Theory]
    [InlineData("", 45.2552, 19.8508)]
    [InlineData("   ", 45.2552, 19.8508)]
    [InlineData("Dunavski park", 90.1, 19.8508)]
    [InlineData("Dunavski park", -90.1, 19.8508)]
    [InlineData("Dunavski park", 45.2552, 180.1)]
    [InlineData("Dunavski park", 45.2552, -180.1)]
    public void Proposed_location_requires_a_name_and_coordinates_within_range(string name, double latitude, double longitude)
    {
        var creation = () => new ProposedLocation(name, latitude, longitude);

        creation.Should().Throw<DomainException>();
    }

    [Fact]
    public void Proposed_location_can_have_only_a_name()
    {
        var location = new ProposedLocation("Dunavski park", null, null);

        location.Name.Should().Be("Dunavski park");
        location.Latitude.Should().BeNull();
        location.Longitude.Should().BeNull();
    }

    [Fact]
    public void Name_of_a_proposed_location_can_have_200_characters()
    {
        var name = new string('a', 200);

        var location = new ProposedLocation(name, null, null);

        location.Name.Should().Be(name);
    }

    [Fact]
    public void Name_of_a_proposed_location_cannot_have_more_than_200_characters()
    {
        var name = new string('a', 201);

        var creation = () => new ProposedLocation(name, null, null);

        creation.Should().Throw<DomainException>();
    }

    [Theory]
    [InlineData(45.2552, null)]
    [InlineData(null, 19.8508)]
    public void Proposed_location_cannot_have_only_one_coordinate(double? latitude, double? longitude)
    {
        var creation = () => new ProposedLocation("Dunavski park", latitude, longitude);

        creation.Should().Throw<DomainException>();
    }
}

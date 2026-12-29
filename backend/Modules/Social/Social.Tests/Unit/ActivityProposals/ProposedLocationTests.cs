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
}

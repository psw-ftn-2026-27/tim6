using FluentAssertions;
using Shared.Domain.Exceptions;
using Social.Domain.Trips;
using Xunit;

namespace Social.Tests.Unit.Trips;

public class DestinationTests
{
    [Theory]
    [InlineData("", 45.2671, 19.8335)]
    [InlineData("   ", 45.2671, 19.8335)]
    [InlineData("Novi Sad", 90.1, 19.8335)]
    [InlineData("Novi Sad", -90.1, 19.8335)]
    [InlineData("Novi Sad", 45.2671, 180.1)]
    [InlineData("Novi Sad", 45.2671, -180.1)]
    public void Destination_requires_a_name_and_coordinates_within_range(string name, double latitude, double longitude)
    {
        var creation = () => new Destination(name, latitude, longitude);

        creation.Should().Throw<DomainException>();
    }
}

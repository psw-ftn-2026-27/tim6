using FluentAssertions;
using Social.Domain.ActivityProposals;
using Xunit;

namespace Social.Tests.Unit.ActivityProposals;

public class TourSearchAreaTests
{
    [Theory]
    [InlineData(45.2671, 19.8335)]
    [InlineData(45.3400, 19.7600)]
    [InlineData(45.2600, 19.8400)]
    public void Nearby_destinations_share_one_search_area(double latitude, double longitude)
    {
        var area = new TourSearchArea(latitude, longitude);

        area.Should().Be(new TourSearchArea(45.3, 19.8));
    }
}

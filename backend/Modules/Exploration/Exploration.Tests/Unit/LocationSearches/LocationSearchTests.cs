using Exploration.Domain.LocationSearches;
using Exploration.Domain.Tours;
using FluentAssertions;
using Shared.Domain.Exceptions;
using Xunit;

namespace Exploration.Tests.Unit.LocationSearches;

public class LocationSearchTests
{
    [Fact]
    public void Search_without_results_can_be_recorded()
    {
        var search = new LocationSearch(new Location(45.2520, 19.8640), new SearchRadius(5), CreateFilters(), 0);

        search.ResultCount.Should().Be(0);
    }

    [Fact]
    public void Search_cannot_have_a_negative_number_of_results()
    {
        var creation = () => new LocationSearch(new Location(45.2520, 19.8640), new SearchRadius(5), CreateFilters(), -1);

        creation.Should().Throw<DomainException>();
    }

    private static SearchFilters CreateFilters()
    {
        return new SearchFilters([TourDifficulty.Easy], ["istorija"], new PriceRange(100, 500));
    }
}

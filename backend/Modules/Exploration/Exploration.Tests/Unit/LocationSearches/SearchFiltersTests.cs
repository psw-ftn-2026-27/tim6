using Exploration.Domain.LocationSearches;
using Exploration.Domain.Tours;
using FluentAssertions;
using Shared.Domain.Exceptions;
using Xunit;

namespace Exploration.Tests.Unit.LocationSearches;

public class SearchFiltersTests
{
    [Theory]
    [InlineData(10, 50, true)]
    [InlineData(11, 5, false)]
    [InlineData(1, 51, false)]
    public void Search_accepts_at_most_ten_tags_of_at_most_fifty_characters(int tagCount, int tagLength, bool accepted)
    {
        var tags = Enumerable.Range(0, tagCount).Select(index => new string('a', tagLength - 1) + index % 10).ToList();

        var creation = () => new SearchFilters([], tags, new PriceRange(null, null));

        if (accepted)
        {
            creation.Should().NotThrow();
        }
        else
        {
            creation.Should().Throw<DomainException>();
        }
    }

    [Fact]
    public void Repeated_difficulties_are_kept_once()
    {
        var filters = new SearchFilters([TourDifficulty.Easy, TourDifficulty.Easy], [], new PriceRange(null, null));

        filters.Difficulties.Should().Equal(TourDifficulty.Easy);
    }
}

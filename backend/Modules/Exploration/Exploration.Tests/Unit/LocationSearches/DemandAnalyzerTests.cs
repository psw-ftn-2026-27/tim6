using Exploration.Domain.LocationSearches;
using Exploration.Domain.Tours;
using FluentAssertions;
using Xunit;

namespace Exploration.Tests.Unit.LocationSearches;

public class DemandAnalyzerTests
{
    private static readonly Location NoviSad = new(45.2480, 19.8530);
    private static readonly Location Belgrade = new(44.8170, 20.4570);
    private static readonly DateOnly Today = DateOnly.FromDateTime(DateTime.UtcNow);
    private static readonly DemandPeriod PeriodIncludingToday = new(Today.AddDays(-7), Today);

    private readonly DemandAnalyzer _analyzer = new();

    private static LocationSearch CreateSearch(Location center, int resultCount) =>
        new(center, new SearchRadius(1), new SearchFilters([], [], new PriceRange(null, null)), resultCount);

    private static LocationSearch CreateSearch(List<TourDifficulty> difficulties, List<string> tags, PriceRange priceRange) =>
        new(NoviSad, new SearchRadius(1), new SearchFilters(difficulties, tags, priceRange), 0);

    [Theory]
    [InlineData(9, 0, false)]
    [InlineData(10, 0, true)]
    [InlineData(10, 2, true)]
    [InlineData(10, 3, false)]
    public void Zone_is_highlighted_only_with_at_least_ten_searches_averaging_fewer_than_three_results(
        int searchCount, int resultCount, bool highlighted)
    {
        var searches = Enumerable.Range(0, searchCount).Select(_ => CreateSearch(NoviSad, resultCount)).ToList();

        var zones = _analyzer.HighlightZones(searches, PeriodIncludingToday);

        zones.Any(zone => zone.Zone == new DemandZone(NoviSad)).Should().Be(highlighted);
    }

    [Fact]
    public void Area_demand_counts_only_searches_inside_the_area()
    {
        var inside = CreateSearch(NoviSad, 1);
        var alsoInside = CreateSearch(new Location(45.2500, 19.8530), 3);
        var outside = CreateSearch(Belgrade, 0);
        var area = new DemandArea(NoviSad, new SearchRadius(1));

        var summary = _analyzer.AnalyzeArea([inside, alsoInside, outside], area, PeriodIncludingToday);

        summary.SearchCount.Should().Be(2);
        summary.AverageResultCount.Should().Be(2);
    }

    [Fact]
    public void Area_demand_counts_no_searches_outside_the_period()
    {
        var search = CreateSearch(NoviSad, 1);
        var area = new DemandArea(NoviSad, new SearchRadius(1));
        var periodEndedYesterday = new DemandPeriod(Today.AddDays(-30), Today.AddDays(-1));

        var summary = _analyzer.AnalyzeArea([search], area, periodEndedYesterday);

        summary.SearchCount.Should().Be(0);
        summary.AverageResultCount.Should().BeNull();
    }

    [Fact]
    public void Area_demand_shows_at_most_three_most_common_values_ordered_by_count_then_alphabetically()
    {
        var searches = new List<LocationSearch>
        {
            CreateSearch([TourDifficulty.Hard, TourDifficulty.Moderate], ["vino", "muzej", "pogled"], new PriceRange(null, 20)),
            CreateSearch([TourDifficulty.Hard, TourDifficulty.Easy], ["vino", "istorija", "reka"], new PriceRange(10, 30)),
            CreateSearch([TourDifficulty.Hard], ["vino", "muzej"], new PriceRange(null, 20)),
            CreateSearch([], ["arhitektura"], new PriceRange(null, null)),
            CreateSearch([], [], new PriceRange(null, null)),
            CreateSearch([], [], new PriceRange(null, null)),
            CreateSearch([], [], new PriceRange(50, null)),
            CreateSearch([], [], new PriceRange(0, 5))
        };
        var area = new DemandArea(NoviSad, new SearchRadius(1));

        var summary = _analyzer.AnalyzeArea(searches, area, PeriodIncludingToday);

        summary.MostCommonDifficulties.Should().Equal(TourDifficulty.Hard, TourDifficulty.Easy, TourDifficulty.Moderate);
        summary.MostCommonTags.Should().Equal("vino", "muzej", "arhitektura");
        summary.MostCommonPriceRanges.Should().Equal(new PriceRange(null, 20), new PriceRange(0, 5), new PriceRange(10, 30));
    }

    [Fact]
    public void Zone_trend_contains_weeks_without_searches_with_a_count_of_zero()
    {
        var searches = new List<LocationSearch> { CreateSearch(NoviSad, 0), CreateSearch(NoviSad, 1) };
        var period = new DemandPeriod(Today.AddDays(-21), Today);

        var details = _analyzer.DescribeZone(searches, new DemandZone(NoviSad), period);

        details.Weeks.Select(week => week.WeekStart).Should().Equal(period.Weeks());
        details.Weeks[^1].SearchCount.Should().Be(2);
        details.Weeks.SkipLast(1).Should().OnlyContain(week => week.SearchCount == 0);
    }
}

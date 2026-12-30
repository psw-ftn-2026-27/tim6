using System.Net;
using System.Net.Http.Json;
using Exploration.Application.DemandInsight;
using Exploration.Domain.LocationSearches;
using Exploration.Domain.Tours;
using Exploration.Tests.Integration.Seeds;
using FluentAssertions;
using Shared.Tests;
using Xunit;

namespace Exploration.Tests.Integration.DemandInsight;

public class DemandInsightQueryTests : BaseIntegrationTest
{
    private const string NoviSadBounds = "south=45.20&west=19.80&north=45.30&east=19.95";
    private const string SalashesBounds = "south=45.28&west=19.74&north=45.32&east=19.80";

    private static readonly DateOnly Today = DateOnly.FromDateTime(DateTime.UtcNow);
    private static readonly string PeriodAroundToday = $"from={Today.AddDays(-14):yyyy-MM-dd}&to={Today.AddDays(1):yyyy-MM-dd}";
    private static readonly string PeriodEndedYesterday = $"from={Today.AddDays(-30):yyyy-MM-dd}&to={Today.AddDays(-1):yyyy-MM-dd}";

    public DemandInsightQueryTests(ExplorationApiFactory factory) : base(factory) { }

    [Fact]
    public async Task Highlighted_zones_for_a_period_including_today_count_the_searches_in_the_visible_part_of_the_map()
    {
        var noviSadZone = new DemandZone(LocationSearchSeed.FirstSearchInNoviSadCenterZone.Center);
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");

        var zones = await client.GetFromJsonAsync<List<HighlightedZoneDto>>(
            $"/api/exploration/demand/zones?{PeriodAroundToday}&{NoviSadBounds}", JsonOptions);

        zones!.Select(zone => (zone.Zone.Row, zone.Zone.Column, zone.SearchCount)).Should().Equal(
            (noviSadZone.Row, noviSadZone.Column,
                LocationSearchSeed.All.Count(search => new DemandZone(search.Center) == noviSadZone)));
    }

    [Fact]
    public async Task Period_that_ended_yesterday_has_no_highlighted_zones()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");

        var zones = await client.GetFromJsonAsync<List<HighlightedZoneDto>>(
            $"/api/exploration/demand/zones?{PeriodEndedYesterday}&{NoviSadBounds}", JsonOptions);

        zones.Should().BeEmpty();
    }

    [Fact]
    public async Task Search_just_inside_the_northern_edge_of_the_area_circle_counts_in_the_area_demand()
    {
        var area = new DemandArea(new Location(45.2300, 19.9000), new SearchRadius(1));
        var searchesInArea = LocationSearchSeed.All.Where(search => area.Contains(search.Center)).ToList();
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");

        var summary = await client.GetFromJsonAsync<DemandSummaryDto>(
            $"/api/exploration/demand/area?latitude=45.2300&longitude=19.9000&radiusKilometers=1&{PeriodAroundToday}", JsonOptions);

        summary!.SearchCount.Should().Be(searchesInArea.Count);
        summary.AverageResultCount.Should().Be(searchesInArea.Average(search => search.ResultCount));
    }

    [Fact]
    public async Task Search_inside_the_zone_near_its_corner_counts_in_the_zone_details()
    {
        var zone = new DemandZone(LocationSearchSeed.SearchNearNorthEastCornerOfNoviSadCenterZone.Center);
        var searchesInZone = LocationSearchSeed.All.Where(search => new DemandZone(search.Center) == zone).ToList();
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");

        var details = await client.GetFromJsonAsync<ZoneDemandDto>(
            $"/api/exploration/demand/zones/{zone.Row}/{zone.Column}?{PeriodAroundToday}", JsonOptions);

        details!.Summary.SearchCount.Should().Be(searchesInZone.Count);
        details.Weeks.Sum(week => week.SearchCount).Should().Be(searchesInZone.Count);
    }

    [Fact]
    public async Task Tour_suggestion_for_a_period_including_today_takes_the_most_requested_difficulty_and_tags_in_the_zone()
    {
        var zone = new DemandZone(LocationSearchSeed.FirstSearchInNoviSadCenterZone.Center);
        var searchesInZone = LocationSearchSeed.All.Where(search => new DemandZone(search.Center) == zone).ToList();
        var mostRequestedDifficulty = searchesInZone
            .SelectMany(search => search.Filters.Difficulties)
            .GroupBy(difficulty => difficulty)
            .MaxBy(group => group.Count())!.Key;
        var mostRequestedTag = searchesInZone
            .SelectMany(search => search.Filters.Tags)
            .GroupBy(tag => tag)
            .MaxBy(group => group.Count())!.Key;
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");

        var suggestion = await client.GetFromJsonAsync<DemandTourSuggestionDto>(
            $"/api/exploration/demand/zones/{zone.Row}/{zone.Column}/tour-suggestion?{PeriodAroundToday}", JsonOptions);

        suggestion!.Difficulty.Should().Be(mostRequestedDifficulty);
        suggestion.Tags.First().Should().Be(mostRequestedTag);
    }

    [Fact]
    public async Task Tour_suggestion_for_a_period_that_ended_yesterday_is_empty()
    {
        var zone = new DemandZone(LocationSearchSeed.FirstSearchInNoviSadCenterZone.Center);
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");

        var suggestion = await client.GetFromJsonAsync<DemandTourSuggestionDto>(
            $"/api/exploration/demand/zones/{zone.Row}/{zone.Column}/tour-suggestion?{PeriodEndedYesterday}", JsonOptions);

        suggestion!.Difficulty.Should().BeNull();
        suggestion.Tags.Should().BeEmpty();
    }

    [Fact]
    public async Task Tour_published_in_the_period_and_then_archived_still_covers_its_zone()
    {
        var salashZone = new DemandZone(TourSeed.ArchivedSalashes.KeyPoints[0].Location);
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");

        var zones = await client.GetFromJsonAsync<List<DemandZoneDto>>(
            $"/api/exploration/demand/zones/covered?{PeriodAroundToday}&{SalashesBounds}", JsonOptions);

        zones!.Select(zone => (zone.Row, zone.Column)).Should().Contain((salashZone.Row, salashZone.Column));
    }

    [Fact]
    public async Task Tour_with_a_key_point_near_the_corner_of_the_zone_counts_in_the_zone_coverage()
    {
        var tour = TourSeed.PublishedOldTownWithKeyPointNearNorthEastCornerOfNoviSadCenterZone;
        var zone = new DemandZone(tour.KeyPoints[0].Location);
        var searchesInZone = LocationSearchSeed.All.Count(search => new DemandZone(search.Center) == zone);
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");

        var coverage = await client.GetFromJsonAsync<ZoneCoverageDto>(
            $"/api/exploration/demand/zones/{zone.Row}/{zone.Column}/coverage?{PeriodAroundToday}", JsonOptions);

        coverage!.FirstPublishedAt.Should().BeCloseTo(tour.PublishedAt!.Value, TimeSpan.FromMilliseconds(1));
        (coverage.SearchCountBefore + coverage.SearchCountAfter).Should().Be(searchesInZone);
    }

    [Theory]
    [MemberData(nameof(DemandInsightAddresses))]
    public async Task Anonymous_user_cannot_see_demand_insight(string address)
    {
        var client = Factory.CreateClient();

        var response = await client.GetAsync(address);

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Theory]
    [MemberData(nameof(DemandInsightAddresses))]
    public async Task Administrator_cannot_see_demand_insight(string address)
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");

        var response = await client.GetAsync(address);

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    public static TheoryData<string> DemandInsightAddresses => new()
    {
        $"/api/exploration/demand/zones?{PeriodAroundToday}&{NoviSadBounds}",
        $"/api/exploration/demand/area?latitude=45.2300&longitude=19.9000&radiusKilometers=1&{PeriodAroundToday}",
        $"/api/exploration/demand/zones/5022/1551?{PeriodAroundToday}",
        $"/api/exploration/demand/zones/5022/1551/tour-suggestion?{PeriodAroundToday}",
        $"/api/exploration/demand/zones/covered?{PeriodAroundToday}&{NoviSadBounds}",
        $"/api/exploration/demand/zones/5022/1551/coverage?{PeriodAroundToday}"
    };
}

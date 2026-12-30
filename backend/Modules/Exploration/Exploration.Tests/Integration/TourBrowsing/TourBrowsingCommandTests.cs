using System.Net;
using System.Net.Http.Json;
using Exploration.Application.TourBrowsing;
using Exploration.Domain.Tours;
using Exploration.Infrastructure.Persistence;
using FluentAssertions;
using Shared.Tests;
using Xunit;

namespace Exploration.Tests.Integration.TourBrowsing;

public class TourBrowsingCommandTests : BaseIntegrationTest
{
    public TourBrowsingCommandTests(ExplorationApiFactory factory) : base(factory) { }

    [Fact]
    public async Task Tourist_search_is_recorded_with_the_sent_place_radius_filters_and_result_count()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.SecondExplorer, "explorer");
        var search = new LocationSearchDto
        {
            Latitude = 45.2520,
            Longitude = 19.8640,
            RadiusKilometers = 10,
            Difficulties = [TourDifficulty.Easy, TourDifficulty.Moderate],
            Tags = ["istorija"],
            MinPrice = 100,
            MaxPrice = 500
        };
        var request = new RecordLocationSearchDto(search, 3);
        using var arrangeContext = Factory.CreateContext<ExplorationDbContext>();
        var searchCountBefore = arrangeContext.LocationSearches.Count();

        var response = await client.PostAsJsonAsync("/api/exploration/tours/location-searches", request);

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var recordedId = await response.Content.ReadFromJsonAsync<Guid>(JsonOptions);
        using var assertContext = Factory.CreateContext<ExplorationDbContext>();
        assertContext.LocationSearches.Count().Should().Be(searchCountBefore + 1);
        var stored = assertContext.LocationSearches.Single(locationSearch => locationSearch.Id == recordedId);
        stored.Center.Should().Be(new Location(search.Latitude, search.Longitude));
        stored.Radius.Kilometers.Should().Be(search.RadiusKilometers);
        stored.Filters.Difficulties.Should().Equal(search.Difficulties);
        stored.Filters.Tags.Should().Equal(search.Tags);
        stored.Filters.PriceRange.Minimum.Should().Be(search.MinPrice);
        stored.Filters.PriceRange.Maximum.Should().Be(search.MaxPrice);
        stored.ResultCount.Should().Be(request.ResultCount);
    }

    [Fact]
    public async Task Search_with_an_unsupported_radius_is_not_recorded()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.SecondExplorer, "explorer");
        var search = new LocationSearchDto { Latitude = 45.2520, Longitude = 19.8640, RadiusKilometers = 3 };
        var request = new RecordLocationSearchDto(search, 1);
        using var arrangeContext = Factory.CreateContext<ExplorationDbContext>();
        var searchCountBefore = arrangeContext.LocationSearches.Count();

        var response = await client.PostAsJsonAsync("/api/exploration/tours/location-searches", request);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        using var assertContext = Factory.CreateContext<ExplorationDbContext>();
        assertContext.LocationSearches.Count().Should().Be(searchCountBefore);
    }

    [Fact]
    public async Task Anonymous_user_cannot_record_a_search()
    {
        var client = Factory.CreateClient();
        var search = new LocationSearchDto { Latitude = 45.2520, Longitude = 19.8640, RadiusKilometers = 5 };
        var request = new RecordLocationSearchDto(search, 1);

        var response = await client.PostAsJsonAsync("/api/exploration/tours/location-searches", request);

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }
}

using Exploration.Contracts;
using Exploration.Tests.Integration.Seeds;
using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;
using Shared.Tests;
using Xunit;

namespace Exploration.Tests.Integration.CompletedTourSharing;

public sealed class GroupTripTourQueryTests : BaseIntegrationTest
{
    public GroupTripTourQueryTests(ExplorationApiFactory factory) : base(factory) { }

    [Fact]
    public async Task Only_published_tours_whose_start_is_within_the_radius_are_found()
    {
        var sahatKula = TourSeed.PublishedFortressUndergroundWithPreview.KeyPoints[0].Location;
        using var scope = Factory.Services.CreateScope();
        var explorationApi = scope.ServiceProvider.GetRequiredService<IExplorationApi>();

        var tours = await explorationApi.GetPublishedToursNearAsync(sahatKula.Latitude, sahatKula.Longitude, 10);

        var tourIds = tours.Select(tour => tour.TourId).ToList();
        tourIds.Should().Contain([TourSeed.PublishedFortressUndergroundWithPreview.Id, TourSeed.PublishedVineyards.Id]);
        tourIds.Should().NotContain(TourSeed.PublishableRiverside.Id, "a draft is not offered even when it is close");
        tourIds.Should().NotContain(TourSeed.ArchivedSalashes.Id, "an archived tour is not offered even when it is close");
        tourIds.Should().NotContain(TourSeed.PublishedKovilMissingFromOffer.Id, "its start is about 12 km away");
    }

    [Fact]
    public async Task Nearby_tour_shows_only_its_public_key_points_in_order()
    {
        var fortress = TourSeed.PublishedFortressUndergroundWithPreview;
        var sahatKula = fortress.KeyPoints[0].Location;
        using var scope = Factory.Services.CreateScope();
        var explorationApi = scope.ServiceProvider.GetRequiredService<IExplorationApi>();

        var tours = await explorationApi.GetPublishedToursNearAsync(sahatKula.Latitude, sahatKula.Longitude, 1);

        var tour = tours.Should().ContainSingle(tour => tour.TourId == fortress.Id).Subject;
        tour.Name.Should().Be(fortress.Name);
        tour.Difficulty.Should().Be("Moderate");
        tour.LengthInKilometers.Should().Be(fortress.Length.Kilometers);
        tour.KeyPoints.Select(keyPoint => keyPoint.Name).Should().Equal("Sahat kula", "Leopoldova kapija");
    }

    [Fact]
    public async Task Tour_with_a_hidden_start_is_found_without_revealing_the_start()
    {
        var palic = TourSeed.PublishedPalicWithoutPreview;
        var start = palic.KeyPoints[0].Location;
        using var scope = Factory.Services.CreateScope();
        var explorationApi = scope.ServiceProvider.GetRequiredService<IExplorationApi>();

        var tours = await explorationApi.GetPublishedToursNearAsync(start.Latitude, start.Longitude, 5);

        tours.Should().ContainSingle(tour => tour.TourId == palic.Id)
            .Which.KeyPoints.Should().BeEmpty();
    }

    [Fact]
    public async Task Tours_by_ids_include_archived_tours_and_skip_unknown_ids()
    {
        var archived = TourSeed.ArchivedSalashes;
        var firstPublicPoint = archived.KeyPoints[0].Location;
        using var scope = Factory.Services.CreateScope();
        var explorationApi = scope.ServiceProvider.GetRequiredService<IExplorationApi>();

        var tours = await explorationApi.GetToursByIdsAsync([archived.Id, Guid.NewGuid()]);

        tours.Keys.Should().BeEquivalentTo([archived.Id]);
        tours[archived.Id].Name.Should().Be(archived.Name);
        tours[archived.Id].Difficulty.Should().Be("Easy");
        tours[archived.Id].LengthInKilometers.Should().Be(archived.Length.Kilometers);
        tours[archived.Id].Latitude.Should().Be(firstPublicPoint.Latitude);
        tours[archived.Id].Longitude.Should().Be(firstPublicPoint.Longitude);
    }

    [Fact]
    public async Task Tour_without_a_public_key_point_has_no_location()
    {
        var palic = TourSeed.PublishedPalicWithoutPreview;
        using var scope = Factory.Services.CreateScope();
        var explorationApi = scope.ServiceProvider.GetRequiredService<IExplorationApi>();

        var tours = await explorationApi.GetToursByIdsAsync([palic.Id]);

        tours[palic.Id].Latitude.Should().BeNull();
        tours[palic.Id].Longitude.Should().BeNull();
    }
}

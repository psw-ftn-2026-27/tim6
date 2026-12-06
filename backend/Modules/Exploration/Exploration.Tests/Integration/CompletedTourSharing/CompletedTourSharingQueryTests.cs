using Exploration.Contracts;
using Exploration.Tests.Integration.Seeds;
using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;
using Shared.Tests;
using Xunit;

namespace Exploration.Tests.Integration.CompletedTourSharing;

public sealed class CompletedTourSharingQueryTests : BaseIntegrationTest
{
    public CompletedTourSharingQueryTests(ExplorationApiFactory factory) : base(factory) { }

    [Fact]
    public async Task Tourist_with_completed_abandoned_and_active_executions_gets_only_the_completed_tour()
    {
        var touristId = TourExecutionSeed.ExplorerWithCompletedAbandonedAndActiveExecutions;
        using var scope = Factory.Services.CreateScope();
        var explorationApi = scope.ServiceProvider.GetRequiredService<IExplorationApi>();

        var completedTours = await explorationApi.GetCompletedToursByUsersAsync([touristId]);

        completedTours[touristId].Select(tour => tour.TourId).Should().Equal(TourSeed.PublishedMonasteries.Id);
    }

    [Fact]
    public async Task Tour_completed_twice_is_returned_once()
    {
        var touristId = TourExecutionSeed.ExplorerWhoCompletedATourTwice;
        using var scope = Factory.Services.CreateScope();
        var explorationApi = scope.ServiceProvider.GetRequiredService<IExplorationApi>();

        var completedTours = await explorationApi.GetCompletedToursByUsersAsync([touristId]);

        completedTours[touristId].Select(tour => tour.TourId).Should().Equal(TourSeed.PublishedMonasteries.Id);
    }

    [Fact]
    public async Task Only_tourists_with_completed_tours_are_returned_each_with_their_own_tours()
    {
        var firstTouristId = TourExecutionSeed.ExplorerWithCompletedAbandonedAndActiveExecutions;
        var secondTouristId = TourExecutionSeed.ExplorerWhoCompletedAnArchivedTour;
        using var scope = Factory.Services.CreateScope();
        var explorationApi = scope.ServiceProvider.GetRequiredService<IExplorationApi>();

        var completedTours = await explorationApi.GetCompletedToursByUsersAsync(
            [firstTouristId, secondTouristId, WellKnownUsers.Explorer, Guid.NewGuid()]);

        completedTours.Keys.Should().BeEquivalentTo([firstTouristId, secondTouristId]);
        completedTours[firstTouristId].Select(tour => tour.TourId).Should().Equal(TourSeed.PublishedMonasteries.Id);
        completedTours[secondTouristId].Select(tour => tour.TourId).Should().Equal(TourSeed.ArchivedSalashes.Id);
    }

    [Fact]
    public async Task Completed_tour_that_was_archived_afterwards_is_returned_as_completed()
    {
        var touristId = TourExecutionSeed.ExplorerWhoCompletedAnArchivedTour;
        using var scope = Factory.Services.CreateScope();
        var explorationApi = scope.ServiceProvider.GetRequiredService<IExplorationApi>();

        var completedTours = await explorationApi.GetCompletedToursByUsersAsync([touristId]);

        completedTours[touristId].Should().Contain(tour => tour.TourId == TourSeed.ArchivedSalashes.Id);
    }

    [Fact]
    public async Task Tourist_is_found_by_a_tag_that_differs_only_in_surrounding_spaces_and_letter_case_with_the_tour_as_entered()
    {
        var touristId = TourExecutionSeed.ExplorerWhoCompletedTheForestTrail;
        var forestTrail = TourSeed.PublishedForestTrailWithUntrimmedTag;
        using var scope = Factory.Services.CreateScope();
        var explorationApi = scope.ServiceProvider.GetRequiredService<IExplorationApi>();

        var completedTours = await explorationApi.GetCompletedToursByTagsAsync(["šuma"]);

        completedTours.Should().ContainKey(touristId);
        var tour = completedTours[touristId].Should().ContainSingle(tour => tour.TourId == forestTrail.Id).Subject;
        tour.Name.Should().Be(forestTrail.Name);
        tour.Tags.Should().Equal("Šuma ", "priroda");
    }

    [Fact]
    public async Task Tourist_whose_completed_tours_have_none_of_the_tags_is_not_returned()
    {
        using var scope = Factory.Services.CreateScope();
        var explorationApi = scope.ServiceProvider.GetRequiredService<IExplorationApi>();

        var completedTours = await explorationApi.GetCompletedToursByTagsAsync(["šuma"]);

        completedTours.Should().ContainKey(TourExecutionSeed.ExplorerWhoCompletedTheForestTrail);
        completedTours.Should().NotContainKey(TourExecutionSeed.ExplorerWhoCompletedAnArchivedTour);
    }

    [Fact]
    public async Task Tourist_whose_only_tour_with_the_tag_was_abandoned_is_not_returned_despite_another_completed_tour()
    {
        using var scope = Factory.Services.CreateScope();
        var explorationApi = scope.ServiceProvider.GetRequiredService<IExplorationApi>();

        var completedTours = await explorationApi.GetCompletedToursByTagsAsync(["šuma"]);

        completedTours.Should().ContainKey(TourExecutionSeed.ExplorerWhoCompletedTheForestTrail);
        completedTours.Should().NotContainKey(TourExecutionSeed.ExplorerWithCompletedAbandonedAndActiveExecutions);
    }

    [Fact]
    public async Task Found_tourist_gets_all_their_completed_tours_including_those_without_the_tag()
    {
        var touristId = TourExecutionSeed.ExplorerWhoCompletedTheForestTrail;
        using var scope = Factory.Services.CreateScope();
        var explorationApi = scope.ServiceProvider.GetRequiredService<IExplorationApi>();

        var completedTours = await explorationApi.GetCompletedToursByTagsAsync(["šuma"]);

        completedTours[touristId].Select(tour => tour.TourId).Should().BeEquivalentTo(
            [TourSeed.PublishedForestTrailWithUntrimmedTag.Id, TourSeed.PublishedPalicWithoutPreview.Id]);
    }

    [Fact]
    public async Task Tourist_matching_through_two_tours_and_two_tags_is_returned_once_with_each_tour_once()
    {
        var touristId = TourExecutionSeed.ExplorerWhoCompletedTheForestTrail;
        using var scope = Factory.Services.CreateScope();
        var explorationApi = scope.ServiceProvider.GetRequiredService<IExplorationApi>();

        var completedTours = await explorationApi.GetCompletedToursByTagsAsync(["šuma", "priroda"]);

        completedTours.Should().ContainKey(touristId);
        completedTours[touristId].Select(tour => tour.TourId).Should().BeEquivalentTo(
            [TourSeed.PublishedForestTrailWithUntrimmedTag.Id, TourSeed.PublishedPalicWithoutPreview.Id]);
    }
}

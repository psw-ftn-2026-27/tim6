using Exploration.Contracts;
using Exploration.Domain.Tours;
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

    [Fact]
    public async Task Completed_tour_carries_its_author_and_the_latest_completion()
    {
        var touristId = TourExecutionSeed.ExplorerWhoCompletedATourTwice;
        var latestCompletion = new[]
        {
            TourExecutionSeed.RepeatingExplorersFirstCompletedMonasteries.EndedAt!.Value,
            TourExecutionSeed.RepeatingExplorersSecondCompletedMonasteries.EndedAt!.Value
        }.Max();
        using var scope = Factory.Services.CreateScope();
        var explorationApi = scope.ServiceProvider.GetRequiredService<IExplorationApi>();

        var completedTours = await explorationApi.GetCompletedToursByUsersAsync([touristId]);

        var tour = completedTours[touristId].Should().ContainSingle().Subject;
        tour.AuthorId.Should().Be(TourSeed.PublishedMonasteries.AuthorId);
        tour.CompletedAt.Should().BeCloseTo(latestCompletion, TimeSpan.FromMilliseconds(1));
    }

    [Fact]
    public async Task Author_gets_the_ids_of_their_published_tours_only()
    {
        var expectedIds = TourSeed.All
            .Where(tour => tour.AuthorId == WellKnownUsers.Explorer && tour.Status == TourStatus.Published)
            .Select(tour => tour.Id);
        using var scope = Factory.Services.CreateScope();
        var explorationApi = scope.ServiceProvider.GetRequiredService<IExplorationApi>();

        var tourIds = await explorationApi.GetPublishedTourIdsByAuthorAsync(WellKnownUsers.Explorer);

        tourIds.Should().BeEquivalentTo(expectedIds);
    }

    [Fact]
    public async Task Tour_cards_tell_whether_each_tour_is_published_and_when_it_stopped_being_published()
    {
        var published = TourSeed.PublishedMonasteries;
        var archived = TourSeed.ArchivedSalashes;
        using var scope = Factory.Services.CreateScope();
        var explorationApi = scope.ServiceProvider.GetRequiredService<IExplorationApi>();

        var cards = await explorationApi.GetTourCardsAsync([published.Id, archived.Id, Guid.NewGuid()]);

        cards.Keys.Should().BeEquivalentTo([published.Id, archived.Id]);
        cards[published.Id].Name.Should().Be(published.Name);
        cards[published.Id].Description.Should().Be(published.Description);
        cards[published.Id].IsPublished.Should().BeTrue();
        cards[published.Id].UnpublishedAt.Should().BeNull();
        cards[archived.Id].IsPublished.Should().BeFalse();
        cards[archived.Id].UnpublishedAt.Should().BeCloseTo(archived.ArchivedAt!.Value, TimeSpan.FromMilliseconds(1));
    }

    [Fact]
    public async Task Search_by_part_of_the_name_ignores_letter_case_and_finds_only_published_tours()
    {
        var expectedIds = TourSeed.All
            .Where(tour => tour.Status == TourStatus.Published && tour.Name.ToLower().Contains("staza"))
            .Select(tour => tour.Id)
            .ToList();
        using var scope = Factory.Services.CreateScope();
        var explorationApi = scope.ServiceProvider.GetRequiredService<IExplorationApi>();

        var found = await explorationApi.SearchPublishedToursByNameAsync("STAZA", 1, 20);

        found.Items.Select(tour => tour.TourId).Should().BeEquivalentTo(expectedIds);
        found.TotalCount.Should().Be(expectedIds.Count);
    }

    [Fact]
    public async Task Search_returns_the_requested_page_with_the_count_of_all_found_tours()
    {
        var publishedCount = TourSeed.All.Count(tour => tour.Status == TourStatus.Published);
        using var scope = Factory.Services.CreateScope();
        var explorationApi = scope.ServiceProvider.GetRequiredService<IExplorationApi>();

        var found = await explorationApi.SearchPublishedToursByNameAsync("", 2, 2);

        found.TotalCount.Should().Be(publishedCount);
        found.Items.Should().HaveCount(Math.Min(2, publishedCount - 2));
    }

    [Fact]
    public async Task Tour_activity_gives_each_user_their_latest_start_and_latest_completion()
    {
        var touristId = TourExecutionSeed.ExplorerWhoCompletedATourTwice;
        var first = TourExecutionSeed.RepeatingExplorersFirstCompletedMonasteries;
        var second = TourExecutionSeed.RepeatingExplorersSecondCompletedMonasteries;
        using var scope = Factory.Services.CreateScope();
        var explorationApi = scope.ServiceProvider.GetRequiredService<IExplorationApi>();

        var activity = await explorationApi.GetTourActivityByUsersAsync(TourSeed.PublishedMonasteries.Id, [touristId, Guid.NewGuid()]);

        activity.Keys.Should().BeEquivalentTo([touristId]);
        activity[touristId].LastStartedAt.Should().BeCloseTo(
            new[] { first.StartedAt, second.StartedAt }.Max(), TimeSpan.FromMilliseconds(1));
        activity[touristId].LastCompletedAt.Should().BeCloseTo(
            new[] { first.EndedAt!.Value, second.EndedAt!.Value }.Max(), TimeSpan.FromMilliseconds(1));
    }

    [Fact]
    public async Task User_who_only_started_the_tour_has_a_start_and_no_completion()
    {
        var touristId = TourExecutionSeed.ExplorerWithCompletedAbandonedAndActiveExecutions;
        using var scope = Factory.Services.CreateScope();
        var explorationApi = scope.ServiceProvider.GetRequiredService<IExplorationApi>();

        var activity = await explorationApi.GetTourActivityByUsersAsync(TourSeed.PublishedPalicWithoutPreview.Id, [touristId]);

        activity[touristId].LastStartedAt.Should().BeCloseTo(
            TourExecutionSeed.MixedExplorersActivePalic.StartedAt, TimeSpan.FromMilliseconds(1));
        activity[touristId].LastCompletedAt.Should().BeNull();
    }
}

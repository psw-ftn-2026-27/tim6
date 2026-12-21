using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using Shared.Domain;
using Shared.Tests;
using Social.Application.TravelCollectionReading;
using Social.Domain.Stories;
using Social.Domain.TravelCollections;
using Social.Tests.Integration.Seeds;
using Xunit;

namespace Social.Tests.Integration.TravelCollectionReading;

public class TravelCollectionReadingQueryTests : BaseIntegrationTest
{
    public TravelCollectionReadingQueryTests(SocialApiFactory factory) : base(factory) { }

    [Fact]
    public async Task Public_collections_include_a_published_collection_of_an_author_the_user_does_not_follow_and_leave_out_a_withdrawn_one()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.SecondExplorer, "explorer");

        var collections = await GetAsync<PageResult<PublicCollectionDto>>(client, "/api/social/collections");

        collections.Items.Select(collection => collection.Id).Should()
            .Contain(TravelCollectionSeed.ExplorersPublishedSalashes.Id)
            .And.NotContain(TravelCollectionSeed.ExplorersWithdrawnPalic.Id);
    }

    [Fact]
    public async Task Filtering_by_tags_keeps_only_collections_with_all_selected_tags()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.SecondExplorer, "explorer");
        CollectionTag[] selected = [CollectionTag.Gastronomy, CollectionTag.Culture];
        var expectedIds = TravelCollectionSeed.All
            .Where(collection => collection.Status == CollectionStatus.Published
                && selected.All(tag => collection.Tags.Contains(tag)))
            .Select(collection => collection.Id);

        var collections = await GetAsync<PageResult<PublicCollectionDto>>(
            client, "/api/social/collections?tags=Gastronomy&tags=Culture");

        collections.Items.Select(collection => collection.Id).Should().BeEquivalentTo(expectedIds)
            .And.NotContain(TravelCollectionSeed.SecondExplorersPublishedMonasteriesTaggedOnlyCulture.Id);
    }

    [Fact]
    public async Task Filtering_by_tour_and_tags_keeps_only_collections_that_match_both()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.SecondExplorer, "explorer");
        var tourId = TourSeed.PublishedMonasteries.Id;
        var expectedIds = TravelCollectionSeed.All
            .Where(collection => collection.Status == CollectionStatus.Published
                && collection.TourId == tourId
                && collection.Tags.Contains(CollectionTag.Culture))
            .Select(collection => collection.Id);

        var collections = await GetAsync<PageResult<PublicCollectionDto>>(
            client, $"/api/social/collections?tourId={tourId}&tags=Culture");

        collections.Items.Select(collection => collection.Id).Should().BeEquivalentTo(expectedIds)
            .And.NotContain(TravelCollectionSeed.ExplorersPublishedSalashes.Id)
            .And.NotContain(TravelCollectionSeed.DemoExplorersPublishedMonasteriesWithoutCulture.Id);
    }

    [Fact]
    public async Task Available_tours_hold_the_tours_of_published_collections_and_not_a_tour_whose_only_collection_is_withdrawn()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.SecondExplorer, "explorer");
        var expectedTourIds = TravelCollectionSeed.All
            .Where(collection => collection.Status == CollectionStatus.Published)
            .Select(collection => collection.TourId)
            .Distinct();

        var tours = await GetAsync<List<CollectionTourDto>>(client, "/api/social/collections/tours");

        tours.Select(tour => tour.TourId).Should().BeEquivalentTo(expectedTourIds)
            .And.NotContain(TourSeed.PublishedPalic.Id);
    }

    [Fact]
    public async Task A_collections_stories_are_the_authors_highlights_of_its_tour_from_oldest_to_newest_with_the_follow_and_like_marks()
    {
        var client = Factory.CreateClientFor(FollowSeed.ThirdExplorer, "explorer");
        var collection = TravelCollectionSeed.SecondExplorersPublishedMonasteriesTaggedOnlyCulture;
        var expectedIds = StorySeed.All
            .Where(story => story.AuthorId == collection.AuthorId
                && story.IsHighlight
                && story.Reference.Type == StoryReferenceType.Tour
                && story.Reference.ReferenceId == collection.TourId)
            .OrderBy(story => story.PublishedAt)
            .Select(story => story.Id);

        var stories = await GetAsync<PublicCollectionStoriesDto>(client, $"/api/social/collections/{collection.Id}/stories");

        stories.TourId.Should().Be(TourSeed.PublishedMonasteries.Id);
        stories.TourName.Should().Be(TourSeed.PublishedMonasteries.Name);
        stories.FollowsAuthor.Should().BeTrue();
        stories.Stories.Select(story => story.Id).Should().Equal(expectedIds);
        stories.Stories.Single(story =>
            story.Id == StorySeed.SecondExplorersEarliestExpiredHighlightedMonasteriesStoryLikedByThirdExplorer.Id)
            .IsLiked.Should().BeTrue();
        stories.Stories.Single(story => story.Id == StorySeed.SecondExplorersExpiredHighlightedMonasteriesStory.Id)
            .IsLiked.Should().BeFalse();
    }

    [Fact]
    public async Task A_withdrawn_collection_cannot_be_opened()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.SecondExplorer, "explorer");

        var response = await client.GetAsync(
            $"/api/social/collections/{TravelCollectionSeed.ExplorersWithdrawnPalic.Id}/stories");

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task Anonymous_user_cannot_see_public_collections()
    {
        var client = Factory.CreateClient();

        var response = await client.GetAsync("/api/social/collections");

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Administrator_cannot_see_public_collections()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");

        var response = await client.GetAsync("/api/social/collections");

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    private static async Task<T> GetAsync<T>(HttpClient client, string url)
    {
        var response = await client.GetAsync(url);

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        return (await response.Content.ReadFromJsonAsync<T>(JsonOptions))!;
    }
}

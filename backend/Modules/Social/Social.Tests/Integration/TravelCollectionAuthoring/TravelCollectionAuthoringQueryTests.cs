using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using Shared.Tests;
using Social.Application.TravelCollectionAuthoring;
using Social.Domain.Stories;
using Social.Tests.Integration.Seeds;
using Xunit;

namespace Social.Tests.Integration.TravelCollectionAuthoring;

public class TravelCollectionAuthoringQueryTests : BaseIntegrationTest
{
    public TravelCollectionAuthoringQueryTests(SocialApiFactory factory) : base(factory) { }

    [Fact]
    public async Task The_authors_collections_group_highlights_by_tour_and_leave_out_stories_about_challenges_and_blogs()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");
        var highlights = StorySeed.All
            .Where(story => story.AuthorId == WellKnownUsers.Explorer && story.IsHighlight)
            .ToList();
        var expectedStoryCounts = highlights
            .Where(story => story.Reference.Type == StoryReferenceType.Tour)
            .GroupBy(story => story.Reference.ReferenceId)
            .ToDictionary(group => group.Key, group => group.Count());

        var groups = await GetAsync<List<TravelCollectionGroupDto>>(client, "/api/social/collections/mine");

        groups.ToDictionary(group => group.TourId, group => group.StoryCount).Should().Equal(expectedStoryCounts);
        groups.Select(group => group.TourId).Should().NotContain(highlights
            .Where(story => story.Reference.Type != StoryReferenceType.Tour)
            .Select(story => story.Reference.ReferenceId));
        groups.Single(group => group.TourId == TourSeed.PublishedSalashes.Id)
            .Collection!.Id.Should().Be(TravelCollectionSeed.ExplorersPublishedSalashes.Id);
        groups.Single(group => group.TourId == TourSeed.PublishedVineyards.Id).Collection.Should().BeNull();
    }

    [Fact]
    public async Task The_stories_of_a_collection_come_from_oldest_to_newest()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");
        var tourId = TourSeed.PublishedVineyards.Id;
        var expectedIds = StorySeed.All
            .Where(story => story.AuthorId == WellKnownUsers.Explorer
                && story.IsHighlight
                && story.Reference.Type == StoryReferenceType.Tour
                && story.Reference.ReferenceId == tourId)
            .OrderBy(story => story.PublishedAt)
            .Select(story => story.Id);

        var stories = await GetAsync<List<CollectionStoryDto>>(client, $"/api/social/collections/tours/{tourId}/stories");

        stories.Select(story => story.Id).Should().Equal(expectedIds);
    }

    private static async Task<T> GetAsync<T>(HttpClient client, string url)
    {
        var response = await client.GetAsync(url);

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        return (await response.Content.ReadFromJsonAsync<T>(JsonOptions))!;
    }
}

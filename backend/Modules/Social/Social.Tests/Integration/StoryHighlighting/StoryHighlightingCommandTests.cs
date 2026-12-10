using System.Net;
using FluentAssertions;
using Shared.Tests;
using Social.Infrastructure.Persistence;
using Social.Tests.Integration.Seeds;
using Xunit;

namespace Social.Tests.Integration.StoryHighlighting;

public class StoryHighlightingCommandTests : BaseIntegrationTest
{
    public StoryHighlightingCommandTests(SocialApiFactory factory) : base(factory) { }

    [Fact]
    public async Task Author_marks_their_story_as_highlight_and_it_is_stored_as_highlight()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");
        var storyId = StorySeed.ExplorersActiveMonasteriesStory.Id;

        var response = await client.PostAsync($"/api/social/stories/{storyId}/highlight", null);

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        using var assertContext = Factory.CreateContext<SocialDbContext>();
        assertContext.Stories.Single(story => story.Id == storyId).IsHighlight.Should().BeTrue();
    }

    [Fact]
    public async Task Marking_a_story_that_does_not_exist_as_highlight_is_rejected()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");
        using var arrangeContext = Factory.CreateContext<SocialDbContext>();
        var highlightCountBefore = arrangeContext.Stories.Count(story => story.IsHighlight);

        var response = await client.PostAsync($"/api/social/stories/{Guid.NewGuid()}/highlight", null);

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        using var assertContext = Factory.CreateContext<SocialDbContext>();
        assertContext.Stories.Count(story => story.IsHighlight).Should().Be(highlightCountBefore);
    }

    [Fact]
    public async Task Marking_another_authors_story_as_highlight_is_rejected_and_the_story_stays_unmarked()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");
        var storyId = StorySeed.SecondExplorersActiveVineyardsStory.Id;

        var response = await client.PostAsync($"/api/social/stories/{storyId}/highlight", null);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        using var assertContext = Factory.CreateContext<SocialDbContext>();
        assertContext.Stories.Single(story => story.Id == storyId).IsHighlight.Should().BeFalse();
    }

    [Fact]
    public async Task Anonymous_user_cannot_mark_a_story_as_highlight()
    {
        var client = Factory.CreateClient();

        var response = await client.PostAsync($"/api/social/stories/{StorySeed.ExplorersActiveMonasteriesStory.Id}/highlight", null);

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Administrator_cannot_mark_a_story_as_highlight()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");

        var response = await client.PostAsync($"/api/social/stories/{StorySeed.ExplorersActiveMonasteriesStory.Id}/highlight", null);

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task Author_removes_the_highlight_and_the_story_stays_stored_without_it()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");
        var storyId = StorySeed.ExplorersExpiredHighlightedRiverbankStory.Id;

        var response = await client.DeleteAsync($"/api/social/stories/{storyId}/highlight");

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        using var assertContext = Factory.CreateContext<SocialDbContext>();
        assertContext.Stories.Single(story => story.Id == storyId).IsHighlight.Should().BeFalse();
    }

    [Fact]
    public async Task Removing_the_highlight_from_the_last_highlight_of_a_tour_removes_the_collection_of_that_tour()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");
        var storyId = StorySeed.ExplorersOnlyExpiredHighlightedSalashesStory.Id;
        var collectionId = TravelCollectionSeed.ExplorersPublishedSalashes.Id;

        var response = await client.DeleteAsync($"/api/social/stories/{storyId}/highlight");

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        using var assertContext = Factory.CreateContext<SocialDbContext>();
        assertContext.Stories.Single(story => story.Id == storyId).IsHighlight.Should().BeFalse();
        assertContext.TravelCollections.Any(collection => collection.Id == collectionId).Should().BeFalse();
    }

    [Fact]
    public async Task Removing_the_highlight_of_a_story_that_does_not_exist_is_rejected()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");
        using var arrangeContext = Factory.CreateContext<SocialDbContext>();
        var highlightCountBefore = arrangeContext.Stories.Count(story => story.IsHighlight);

        var response = await client.DeleteAsync($"/api/social/stories/{Guid.NewGuid()}/highlight");

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        using var assertContext = Factory.CreateContext<SocialDbContext>();
        assertContext.Stories.Count(story => story.IsHighlight).Should().Be(highlightCountBefore);
    }

    [Fact]
    public async Task Removing_the_highlight_of_another_authors_story_is_rejected_and_the_story_stays_a_highlight()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");
        var storyId = StorySeed.SecondExplorersExpiredHighlightedMonasteriesStory.Id;

        var response = await client.DeleteAsync($"/api/social/stories/{storyId}/highlight");

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        using var assertContext = Factory.CreateContext<SocialDbContext>();
        assertContext.Stories.Single(story => story.Id == storyId).IsHighlight.Should().BeTrue();
    }

    [Fact]
    public async Task Anonymous_user_cannot_remove_a_highlight()
    {
        var client = Factory.CreateClient();

        var response = await client.DeleteAsync($"/api/social/stories/{StorySeed.ExplorersExpiredHighlightedRiverbankStory.Id}/highlight");

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Administrator_cannot_remove_a_highlight()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");

        var response = await client.DeleteAsync($"/api/social/stories/{StorySeed.ExplorersExpiredHighlightedRiverbankStory.Id}/highlight");

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }
}

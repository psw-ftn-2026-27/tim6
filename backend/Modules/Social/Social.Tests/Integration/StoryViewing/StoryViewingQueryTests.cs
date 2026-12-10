using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using Shared.Tests;
using Social.Application.StoryViewing;
using Social.Domain.Stories;
using Social.Tests.Integration.Seeds;
using Xunit;

namespace Social.Tests.Integration.StoryViewing;

public class StoryViewingQueryTests : BaseIntegrationTest
{
    private static readonly Guid Follower = FollowSeed.ThirdExplorer;

    public StoryViewingQueryTests(SocialApiFactory factory) : base(factory) { }

    [Fact]
    public async Task Followed_stories_hold_only_followed_users_with_an_active_story_and_put_users_with_unviewed_stories_first()
    {
        var client = Factory.CreateClientFor(Follower, "explorer");

        var authors = await GetAsync<List<FollowedStoryAuthorDto>>(client, "/api/social/stories/followed");

        authors.Select(author => author.UserId).Should().Equal(WellKnownUsers.SecondExplorer, FollowSeed.DemoExplorer);
        authors.Select(author => author.HasUnviewedStories).Should().Equal(true, false);
    }

    [Fact]
    public async Task A_users_stories_hold_only_their_active_stories_from_oldest_to_newest_with_the_followers_view_and_like_marks()
    {
        var client = Factory.CreateClientFor(Follower, "explorer");
        var activeSince = DateTime.UtcNow - Story.ActiveDuration;
        var expectedIds = StorySeed.All
            .Where(story => story.AuthorId == WellKnownUsers.SecondExplorer && story.PublishedAt > activeSince)
            .OrderBy(story => story.PublishedAt)
            .Select(story => story.Id);

        var stories = await GetAsync<List<StoryDto>>(client, $"/api/social/stories/users/{WellKnownUsers.SecondExplorer}");

        stories.Select(story => story.Id).Should().Equal(expectedIds);
        var viewedAndLiked = stories.Single(story =>
            story.Id == StorySeed.SecondExplorersEarlierActiveMonasteriesStoryViewedAndLikedByThirdExplorer.Id);
        viewedAndLiked.IsViewed.Should().BeTrue();
        viewedAndLiked.IsLiked.Should().BeTrue();
        var unseen = stories.Single(story => story.Id == StorySeed.SecondExplorersActiveVineyardsStory.Id);
        unseen.IsViewed.Should().BeFalse();
        unseen.IsLiked.Should().BeFalse();
    }

    [Fact]
    public async Task A_users_highlights_include_expired_highlights()
    {
        var client = Factory.CreateClientFor(Follower, "explorer");
        var expectedIds = StorySeed.All
            .Where(story => story.AuthorId == WellKnownUsers.SecondExplorer && story.IsHighlight)
            .OrderBy(story => story.PublishedAt)
            .Select(story => story.Id);

        var highlights = await GetAsync<List<StoryDto>>(
            client, $"/api/social/stories/users/{WellKnownUsers.SecondExplorer}/highlights");

        highlights.Select(highlight => highlight.Id).Should().Equal(expectedIds)
            .And.Contain(StorySeed.SecondExplorersExpiredHighlightedMonasteriesStory.Id);
    }

    [Fact]
    public async Task A_user_who_does_not_follow_the_author_gets_none_of_their_stories()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");

        var stories = await GetAsync<List<StoryDto>>(client, $"/api/social/stories/users/{WellKnownUsers.SecondExplorer}");

        stories.Should().BeEmpty();
    }

    [Fact]
    public async Task A_user_who_does_not_follow_the_author_gets_none_of_their_highlights()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");

        var highlights = await GetAsync<List<StoryDto>>(
            client, $"/api/social/stories/users/{WellKnownUsers.SecondExplorer}/highlights");

        highlights.Should().BeEmpty();
    }

    private static async Task<T> GetAsync<T>(HttpClient client, string url)
    {
        var response = await client.GetAsync(url);

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        return (await response.Content.ReadFromJsonAsync<T>(JsonOptions))!;
    }
}

using System.Net;
using FluentAssertions;
using Shared.Tests;
using Social.Infrastructure.Persistence;
using Social.Tests.Integration.Seeds;
using Xunit;

namespace Social.Tests.Integration.StoryViewing;

public class StoryViewingCommandTests : BaseIntegrationTest
{
    private static readonly Guid Follower = FollowSeed.ThirdExplorer;
    private const string AnyId = "00000000-0000-0000-0000-000000000000";

    public StoryViewingCommandTests(SocialApiFactory factory) : base(factory) { }

    [Fact]
    public async Task A_follower_views_a_story_and_the_view_is_stored()
    {
        var client = Factory.CreateClientFor(Follower, "explorer");
        var storyId = StorySeed.SecondExplorersActiveVineyardsStory.Id;

        var response = await client.PostAsync($"/api/social/stories/{storyId}/views", null);

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        using var assertContext = Factory.CreateContext<SocialDbContext>();
        assertContext.Stories.Single(story => story.Id == storyId).Views
            .Should().ContainSingle(view => view.ViewerId == Follower);
    }

    [Fact]
    public async Task Viewing_a_story_that_does_not_exist_is_rejected()
    {
        var client = Factory.CreateClientFor(Follower, "explorer");
        var viewedCountBefore = CountStoriesViewedBy(Follower);

        var response = await client.PostAsync($"/api/social/stories/{Guid.NewGuid()}/views", null);

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        CountStoriesViewedBy(Follower).Should().Be(viewedCountBefore);
    }

    [Fact]
    public async Task Viewing_an_expired_story_that_is_not_a_highlight_is_rejected_and_no_view_is_stored()
    {
        var client = Factory.CreateClientFor(Follower, "explorer");
        var storyId = StorySeed.ExplorersExpiredVineyardsStory.Id;

        var response = await client.PostAsync($"/api/social/stories/{storyId}/views", null);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        using var assertContext = Factory.CreateContext<SocialDbContext>();
        assertContext.Stories.Single(story => story.Id == storyId).Views
            .Should().NotContain(view => view.ViewerId == Follower);
    }

    [Fact]
    public async Task A_follower_likes_a_story_and_the_like_is_stored()
    {
        var client = Factory.CreateClientFor(Follower, "explorer");
        var storyId = StorySeed.SecondExplorersActiveVineyardsStory.Id;

        var response = await client.PostAsync($"/api/social/stories/{storyId}/like", null);

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        using var assertContext = Factory.CreateContext<SocialDbContext>();
        assertContext.Stories.Single(story => story.Id == storyId).Likes
            .Should().ContainSingle(like => like.UserId == Follower);
    }

    [Fact]
    public async Task Liking_a_story_that_does_not_exist_is_rejected()
    {
        var client = Factory.CreateClientFor(Follower, "explorer");
        var likedCountBefore = CountStoriesLikedBy(Follower);

        var response = await client.PostAsync($"/api/social/stories/{Guid.NewGuid()}/like", null);

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        CountStoriesLikedBy(Follower).Should().Be(likedCountBefore);
    }

    [Fact]
    public async Task A_user_who_does_not_follow_the_author_cannot_like_their_story_and_no_like_is_stored()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");
        var storyId = StorySeed.SecondExplorersActiveVineyardsStory.Id;

        var response = await client.PostAsync($"/api/social/stories/{storyId}/like", null);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        using var assertContext = Factory.CreateContext<SocialDbContext>();
        assertContext.Stories.Single(story => story.Id == storyId).Likes
            .Should().NotContain(like => like.UserId == WellKnownUsers.Explorer);
    }

    [Fact]
    public async Task A_follower_removes_their_like_and_the_like_is_gone()
    {
        var client = Factory.CreateClientFor(Follower, "explorer");
        var storyId = StorySeed.SecondExplorersEarlierActiveMonasteriesStoryViewedAndLikedByThirdExplorer.Id;

        var response = await client.DeleteAsync($"/api/social/stories/{storyId}/like");

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        using var assertContext = Factory.CreateContext<SocialDbContext>();
        assertContext.Stories.Single(story => story.Id == storyId).Likes
            .Should().NotContain(like => like.UserId == Follower);
    }

    [Fact]
    public async Task Removing_a_like_from_a_story_that_does_not_exist_is_rejected()
    {
        var client = Factory.CreateClientFor(Follower, "explorer");
        var likedCountBefore = CountStoriesLikedBy(Follower);

        var response = await client.DeleteAsync($"/api/social/stories/{Guid.NewGuid()}/like");

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        CountStoriesLikedBy(Follower).Should().Be(likedCountBefore);
    }

    [Fact]
    public async Task Removing_a_like_that_does_not_exist_is_rejected_and_the_storys_likes_stay_unchanged()
    {
        var client = Factory.CreateClientFor(Follower, "explorer");
        var storyId = StorySeed.SecondExplorersActiveVineyardsStory.Id;
        using var arrangeContext = Factory.CreateContext<SocialDbContext>();
        var likesBefore = arrangeContext.Stories.Single(story => story.Id == storyId).Likes.ToList();

        var response = await client.DeleteAsync($"/api/social/stories/{storyId}/like");

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        using var assertContext = Factory.CreateContext<SocialDbContext>();
        assertContext.Stories.Single(story => story.Id == storyId).Likes.Should().BeEquivalentTo(likesBefore);
    }

    [Theory]
    [InlineData("POST", $"/api/social/stories/{AnyId}/views")]
    [InlineData("POST", $"/api/social/stories/{AnyId}/like")]
    [InlineData("DELETE", $"/api/social/stories/{AnyId}/like")]
    public async Task Anonymous_user_cannot_view_or_like_a_story(string method, string url)
    {
        var client = Factory.CreateClient();

        var response = await client.SendAsync(new HttpRequestMessage(new HttpMethod(method), url));

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Theory]
    [InlineData("POST", $"/api/social/stories/{AnyId}/views")]
    [InlineData("POST", $"/api/social/stories/{AnyId}/like")]
    [InlineData("DELETE", $"/api/social/stories/{AnyId}/like")]
    public async Task Administrator_cannot_view_or_like_a_story(string method, string url)
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");

        var response = await client.SendAsync(new HttpRequestMessage(new HttpMethod(method), url));

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    private int CountStoriesViewedBy(Guid userId)
    {
        using var context = Factory.CreateContext<SocialDbContext>();
        return context.Stories.Count(story => story.Views.Any(view => view.ViewerId == userId));
    }

    private int CountStoriesLikedBy(Guid userId)
    {
        using var context = Factory.CreateContext<SocialDbContext>();
        return context.Stories.Count(story => story.Likes.Any(like => like.UserId == userId));
    }
}

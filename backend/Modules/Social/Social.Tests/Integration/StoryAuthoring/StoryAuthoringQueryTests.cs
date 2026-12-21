using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using Exploration.Domain.TourExecutions;
using Shared.Tests;
using Social.Domain.Blogs;
using Social.Application.StoryAuthoring;
using Social.Tests.Integration.Seeds;
using Xunit;

namespace Social.Tests.Integration.StoryAuthoring;

public class StoryAuthoringQueryTests : BaseIntegrationTest
{
    public StoryAuthoringQueryTests(SocialApiFactory factory) : base(factory) { }

    [Fact]
    public async Task My_stories_hold_the_authors_active_expired_and_highlighted_stories_without_other_authors_stories()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");
        var expectedIds = StorySeed.All
            .Where(story => story.AuthorId == WellKnownUsers.Explorer)
            .Select(story => story.Id);

        var stories = (await client.GetFromJsonAsync<List<MyStoryDto>>("/api/social/stories/mine", JsonOptions))!;

        stories.Select(story => story.Id).Should().BeEquivalentTo(expectedIds);
        var active = stories.Single(story => story.Id == StorySeed.ExplorersActiveMonasteriesStory.Id);
        active.IsActive.Should().BeTrue();
        active.IsHighlight.Should().BeFalse();
        var expired = stories.Single(story => story.Id == StorySeed.ExplorersExpiredVineyardsStory.Id);
        expired.IsActive.Should().BeFalse();
        expired.IsHighlight.Should().BeFalse();
        var highlight = stories.Single(story => story.Id == StorySeed.ExplorersExpiredHighlightedRiverbankStory.Id);
        highlight.IsActive.Should().BeFalse();
        highlight.IsHighlight.Should().BeTrue();
    }

    [Fact]
    public async Task My_stories_carry_each_storys_view_and_like_counts_and_zeros_for_a_story_nobody_viewed_or_liked()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");
        var expectedCounts = StorySeed.All
            .Where(story => story.AuthorId == WellKnownUsers.Explorer)
            .Select(story => (story.Id, story.Views.Count, story.Likes.Count));

        var stories = (await client.GetFromJsonAsync<List<MyStoryDto>>("/api/social/stories/mine", JsonOptions))!;

        stories.Select(story => (story.Id, story.ViewCount, story.LikeCount)).Should().BeEquivalentTo(expectedCounts);
    }

    [Fact]
    public async Task Story_insights_list_each_user_once_with_their_email_likers_first_and_newest_first_within_each_part()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");
        var story = StorySeed.ExplorersEarlierActiveVineyardsStoryViewedByFourUsersAndLikedByTwo;

        var insights = (await client.GetFromJsonAsync<StoryInsightsDto>(
            $"/api/social/stories/mine/{story.Id}/insights", JsonOptions))!;

        insights.Image.Should().Be(story.Image);
        insights.ViewCount.Should().Be(story.Views.Count);
        insights.LikeCount.Should().Be(story.Likes.Count);
        insights.Users.Select(user => (user.UserId, user.Email, user.HasLiked)).Should().Equal(
            (FollowSeed.DemoExplorer, FollowSeed.DemoExplorerEmail, true),
            (FollowSeed.ThirdDemoExplorer, FollowSeed.ThirdDemoExplorerEmail, true),
            (FollowSeed.ThirdExplorer, (string?)null, false),
            (FollowSeed.SecondDemoExplorer, FollowSeed.SecondDemoExplorerEmail, false));
    }

    [Fact]
    public async Task Insights_into_an_expired_story_include_the_view_of_a_user_who_does_not_follow_the_author()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");
        var story = StorySeed.ExplorersExpiredMonasteriesStoryViewedBySecondDemoExplorerWhoDoesNotFollow;

        var insights = (await client.GetFromJsonAsync<StoryInsightsDto>(
            $"/api/social/stories/mine/{story.Id}/insights", JsonOptions))!;

        insights.ViewCount.Should().Be(story.Views.Count);
        insights.Users.Select(user => user.UserId).Should().Contain(FollowSeed.SecondDemoExplorer);
    }

    [Fact]
    public async Task Insights_into_another_authors_story_are_refused()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");

        var response = await client.GetAsync(
            $"/api/social/stories/mine/{StorySeed.SecondExplorersEarlierActiveMonasteriesStoryViewedAndLikedByThirdExplorer.Id}/insights");

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task Reference_options_hold_the_authors_completed_tours_solved_challenges_and_only_published_blogs()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");
        var expectedTourIds = TourExecutionSeed.All
            .Where(execution => execution.TouristId == WellKnownUsers.Explorer && execution.Status == TourExecutionStatus.Completed)
            .Select(execution => execution.TourId);
        var expectedChallengeIds = ChallengeProgressSeed.All
            .Where(progress => progress.TouristId == WellKnownUsers.Explorer && progress.SolvedAt != null)
            .Select(progress => progress.ChallengeId);
        var expectedBlogIds = BlogSeed.All
            .Where(blog => blog.AuthorId == WellKnownUsers.Explorer && blog.Status == BlogStatus.Published)
            .Select(blog => blog.Id);

        var options = (await client.GetFromJsonAsync<StoryReferenceOptionsDto>("/api/social/stories/reference-options", JsonOptions))!;

        options.Tours.Select(tour => tour.Id).Should().BeEquivalentTo(expectedTourIds);
        options.Challenges.Select(challenge => challenge.Id).Should().BeEquivalentTo(expectedChallengeIds);
        options.Blogs.Select(blog => blog.Id).Should().BeEquivalentTo(expectedBlogIds);
    }
}

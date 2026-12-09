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

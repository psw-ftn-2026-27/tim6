using System.Net.Http.Json;
using FluentAssertions;
using Shared.Tests;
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
}

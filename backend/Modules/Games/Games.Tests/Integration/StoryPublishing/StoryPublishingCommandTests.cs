using System.Net;
using FluentAssertions;
using Games.Domain.Challenges;
using Games.Domain.Stories;
using Games.Infrastructure.Persistence;
using Games.Tests.Integration.Seeds;
using Shared.Tests;
using Xunit;

namespace Games.Tests.Integration.StoryPublishing;

public class StoryPublishingCommandTests : BaseIntegrationTest
{
    public StoryPublishingCommandTests(GamesApiFactory factory) : base(factory) { }

    private Story ReadStory(Guid storyId)
    {
        using var context = Factory.CreateContext<GamesDbContext>();
        return context.Stories.Single(story => story.Id == storyId);
    }

    [Fact]
    public async Task Administrator_publishes_a_complete_draft()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");

        var response = await client.PostAsync($"/api/games/stories/{StorySeed.CompleteDraftClockmaker.Id}/publish", null);

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        var stored = ReadStory(StorySeed.CompleteDraftClockmaker.Id);
        stored.Status.Should().Be(ChallengeStatus.Published);
        stored.FirstPublishedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromMinutes(1));
    }

    [Fact]
    public async Task Republished_story_keeps_the_time_of_its_first_publishing()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");

        var response = await client.PostAsync($"/api/games/stories/{StorySeed.RetiredMusician.Id}/publish", null);

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        var stored = ReadStory(StorySeed.RetiredMusician.Id);
        stored.Status.Should().Be(ChallengeStatus.Published);
        stored.FirstPublishedAt.Should().Be(StorySeed.RetiredMusician.FirstPublishedAt);
    }

    [Fact]
    public async Task Incomplete_draft_cannot_be_published_and_stays_a_draft()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");

        var response = await client.PostAsync($"/api/games/stories/{StorySeed.IncompleteDraftFerryman.Id}/publish", null);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        var stored = ReadStory(StorySeed.IncompleteDraftFerryman.Id);
        stored.Status.Should().Be(ChallengeStatus.Draft);
        stored.FirstPublishedAt.Should().BeNull();
    }

    [Fact]
    public async Task Unknown_story_cannot_be_published()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");
        var storyId = Guid.NewGuid();

        var response = await client.PostAsync($"/api/games/stories/{storyId}/publish", null);

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        using var assertContext = Factory.CreateContext<GamesDbContext>();
        assertContext.Stories.Any(story => story.Id == storyId).Should().BeFalse();
    }

    [Fact]
    public async Task Anonymous_user_cannot_publish_a_story()
    {
        var client = Factory.CreateClient();

        var response = await client.PostAsync($"/api/games/stories/{StorySeed.CompleteDraftClockmaker.Id}/publish", null);

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Explorer_cannot_publish_a_story()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");

        var response = await client.PostAsync($"/api/games/stories/{StorySeed.CompleteDraftClockmaker.Id}/publish", null);

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task Administrator_retires_a_published_story()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");

        var response = await client.PostAsync($"/api/games/stories/{StorySeed.PublishedPainter.Id}/retire", null);

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        ReadStory(StorySeed.PublishedPainter.Id).Status.Should().Be(ChallengeStatus.Retired);
    }

    [Fact]
    public async Task Draft_cannot_be_retired_and_stays_a_draft()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");

        var response = await client.PostAsync($"/api/games/stories/{StorySeed.CompleteDraftClockmaker.Id}/retire", null);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        ReadStory(StorySeed.CompleteDraftClockmaker.Id).Status.Should().Be(ChallengeStatus.Draft);
    }

    [Fact]
    public async Task Unknown_story_cannot_be_retired()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");
        var storyId = Guid.NewGuid();

        var response = await client.PostAsync($"/api/games/stories/{storyId}/retire", null);

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        using var assertContext = Factory.CreateContext<GamesDbContext>();
        assertContext.Stories.Any(story => story.Id == storyId).Should().BeFalse();
    }

    [Fact]
    public async Task Anonymous_user_cannot_retire_a_story()
    {
        var client = Factory.CreateClient();

        var response = await client.PostAsync($"/api/games/stories/{StorySeed.PublishedPainter.Id}/retire", null);

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Explorer_cannot_retire_a_story()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");

        var response = await client.PostAsync($"/api/games/stories/{StorySeed.PublishedPainter.Id}/retire", null);

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task Administrator_archives_a_retired_story()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");

        var response = await client.PostAsync($"/api/games/stories/{StorySeed.RetiredMusician.Id}/archive", null);

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        ReadStory(StorySeed.RetiredMusician.Id).Status.Should().Be(ChallengeStatus.Archived);
    }

    [Fact]
    public async Task Published_story_cannot_be_archived_and_stays_published()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");

        var response = await client.PostAsync($"/api/games/stories/{StorySeed.PublishedPainter.Id}/archive", null);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        ReadStory(StorySeed.PublishedPainter.Id).Status.Should().Be(ChallengeStatus.Published);
    }

    [Fact]
    public async Task Unknown_story_cannot_be_archived()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");
        var storyId = Guid.NewGuid();

        var response = await client.PostAsync($"/api/games/stories/{storyId}/archive", null);

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        using var assertContext = Factory.CreateContext<GamesDbContext>();
        assertContext.Stories.Any(story => story.Id == storyId).Should().BeFalse();
    }

    [Fact]
    public async Task Anonymous_user_cannot_archive_a_story()
    {
        var client = Factory.CreateClient();

        var response = await client.PostAsync($"/api/games/stories/{StorySeed.RetiredMusician.Id}/archive", null);

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Explorer_cannot_archive_a_story()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");

        var response = await client.PostAsync($"/api/games/stories/{StorySeed.RetiredMusician.Id}/archive", null);

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }
}

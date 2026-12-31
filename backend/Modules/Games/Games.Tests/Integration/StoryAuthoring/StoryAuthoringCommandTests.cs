using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using Games.Application.StoryAuthoring;
using Games.Domain.Challenges;
using Games.Domain.Stories;
using Games.Infrastructure.Persistence;
using Games.Tests.Integration.Seeds;
using Shared.Tests;
using Xunit;

namespace Games.Tests.Integration.StoryAuthoring;

public class StoryAuthoringCommandTests : BaseIntegrationTest
{
    public StoryAuthoringCommandTests(GamesApiFactory factory) : base(factory) { }

    private static StoryDetailsDto CreateDetails(int xp = 70) =>
        new("Vodeničarev dnevnik", xp, 4, "Dnevnik je pronađen ispod praga.");

    [Fact]
    public async Task Administrator_creates_a_draft_without_episodes()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");
        var request = CreateDetails();
        using var arrangeContext = Factory.CreateContext<GamesDbContext>();
        var storyCountBefore = arrangeContext.Stories.Count();

        var response = await client.PostAsJsonAsync("/api/games/stories", request);

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var createdId = await response.Content.ReadFromJsonAsync<Guid>(JsonOptions);
        using var assertContext = Factory.CreateContext<GamesDbContext>();
        assertContext.Stories.Count().Should().Be(storyCountBefore + 1);
        var stored = assertContext.Stories.Single(story => story.Id == createdId);
        stored.Name.Should().Be(request.Name);
        stored.Xp.Should().Be(70);
        stored.ReleaseGapInDays.Should().Be(4);
        stored.FinalText.Should().Be(request.FinalText);
        stored.Status.Should().Be(ChallengeStatus.Draft);
        stored.FirstPublishedAt.Should().BeNull();
        stored.Episodes.Should().BeEmpty();
    }

    [Fact]
    public async Task Story_with_too_much_xp_is_not_stored()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");
        using var arrangeContext = Factory.CreateContext<GamesDbContext>();
        var storyCountBefore = arrangeContext.Stories.Count();

        var response = await client.PostAsJsonAsync("/api/games/stories", CreateDetails(101));

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        using var assertContext = Factory.CreateContext<GamesDbContext>();
        assertContext.Stories.Count().Should().Be(storyCountBefore);
    }

    [Fact]
    public async Task Anonymous_user_cannot_create_a_story()
    {
        var client = Factory.CreateClient();

        var response = await client.PostAsJsonAsync("/api/games/stories", CreateDetails());

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Explorer_cannot_create_a_story()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");

        var response = await client.PostAsJsonAsync("/api/games/stories", CreateDetails());

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task Edited_draft_is_stored_with_its_new_details()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");
        var request = CreateDetails();

        var response = await client.PutAsJsonAsync($"/api/games/stories/{StorySeed.CompleteDraftClockmaker.Id}", request);

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        using var assertContext = Factory.CreateContext<GamesDbContext>();
        var stored = assertContext.Stories.Single(story => story.Id == StorySeed.CompleteDraftClockmaker.Id);
        stored.Name.Should().Be(request.Name);
        stored.Xp.Should().Be(70);
        stored.ReleaseGapInDays.Should().Be(4);
        stored.FinalText.Should().Be(request.FinalText);
    }

    [Fact]
    public async Task Published_story_is_not_edited_and_keeps_its_details()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");
        var seeded = StorySeed.PublishedPainter;

        var response = await client.PutAsJsonAsync($"/api/games/stories/{seeded.Id}", CreateDetails());

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        using var assertContext = Factory.CreateContext<GamesDbContext>();
        var stored = assertContext.Stories.Single(story => story.Id == seeded.Id);
        stored.Name.Should().Be(seeded.Name);
        stored.Xp.Should().Be(seeded.Xp);
        stored.ReleaseGapInDays.Should().Be(seeded.ReleaseGapInDays);
        stored.FinalText.Should().Be(seeded.FinalText);
    }

    [Fact]
    public async Task Unknown_story_cannot_be_edited()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");

        var response = await client.PutAsJsonAsync($"/api/games/stories/{Guid.NewGuid()}", CreateDetails());

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        using var assertContext = Factory.CreateContext<GamesDbContext>();
        assertContext.Stories.Any(story => story.Name == "Vodeničarev dnevnik").Should().BeFalse();
    }

    [Fact]
    public async Task Anonymous_user_cannot_edit_a_story()
    {
        var client = Factory.CreateClient();

        var response = await client.PutAsJsonAsync($"/api/games/stories/{StorySeed.CompleteDraftClockmaker.Id}", CreateDetails());

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Explorer_cannot_edit_a_story()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");

        var response = await client.PutAsJsonAsync($"/api/games/stories/{StorySeed.CompleteDraftClockmaker.Id}", CreateDetails());

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task Deleted_draft_no_longer_exists_together_with_its_episodes()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");
        var episodeIds = StorySeed.CompleteDraftClockmaker.Episodes.Select(episode => episode.Id).ToList();

        var response = await client.DeleteAsync($"/api/games/stories/{StorySeed.CompleteDraftClockmaker.Id}");

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        using var assertContext = Factory.CreateContext<GamesDbContext>();
        assertContext.Stories.Any(story => story.Id == StorySeed.CompleteDraftClockmaker.Id).Should().BeFalse();
        assertContext.Set<Episode>().Any(episode => episodeIds.Contains(episode.Id)).Should().BeFalse();
    }

    [Fact]
    public async Task Deleted_archived_story_no_longer_exists_together_with_its_episodes()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");
        var episodeIds = StorySeed.ArchivedPostman.Episodes.Select(episode => episode.Id).ToList();

        var response = await client.DeleteAsync($"/api/games/stories/{StorySeed.ArchivedPostman.Id}");

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        using var assertContext = Factory.CreateContext<GamesDbContext>();
        assertContext.Stories.Any(story => story.Id == StorySeed.ArchivedPostman.Id).Should().BeFalse();
        assertContext.Set<Episode>().Any(episode => episodeIds.Contains(episode.Id)).Should().BeFalse();
    }

    [Fact]
    public async Task Archived_story_that_an_explorer_started_cannot_be_deleted_and_remains()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");

        var response = await client.DeleteAsync($"/api/games/stories/{StorySeed.ArchivedGardener.Id}");

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        using var assertContext = Factory.CreateContext<GamesDbContext>();
        assertContext.Stories.Any(story => story.Id == StorySeed.ArchivedGardener.Id).Should().BeTrue();
    }

    [Fact]
    public async Task Published_story_cannot_be_deleted_and_remains()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");

        var response = await client.DeleteAsync($"/api/games/stories/{StorySeed.PublishedPainter.Id}");

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        using var assertContext = Factory.CreateContext<GamesDbContext>();
        assertContext.Stories.Any(story => story.Id == StorySeed.PublishedPainter.Id).Should().BeTrue();
    }

    [Fact]
    public async Task Unknown_story_cannot_be_deleted()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");
        using var arrangeContext = Factory.CreateContext<GamesDbContext>();
        var storyCountBefore = arrangeContext.Stories.Count();

        var response = await client.DeleteAsync($"/api/games/stories/{Guid.NewGuid()}");

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        using var assertContext = Factory.CreateContext<GamesDbContext>();
        assertContext.Stories.Count().Should().Be(storyCountBefore);
    }

    [Fact]
    public async Task Anonymous_user_cannot_delete_a_story()
    {
        var client = Factory.CreateClient();

        var response = await client.DeleteAsync($"/api/games/stories/{StorySeed.CompleteDraftClockmaker.Id}");

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Explorer_cannot_delete_a_story()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");

        var response = await client.DeleteAsync($"/api/games/stories/{StorySeed.CompleteDraftClockmaker.Id}");

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }
}

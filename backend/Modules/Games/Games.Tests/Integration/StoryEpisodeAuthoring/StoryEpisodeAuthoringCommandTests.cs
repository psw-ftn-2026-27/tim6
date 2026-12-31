using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using Games.Application.Challenges;
using Games.Application.Quizzes;
using Games.Application.StoryEpisodeAuthoring;
using Games.Domain.Challenges;
using Games.Domain.Quizzes;
using Games.Domain.Stories;
using Games.Infrastructure.Persistence;
using Games.Tests.Integration.Seeds;
using Shared.Tests;
using Xunit;

namespace Games.Tests.Integration.StoryEpisodeAuthoring;

public class StoryEpisodeAuthoringCommandTests : BaseIntegrationTest
{
    public StoryEpisodeAuthoringCommandTests(GamesApiFactory factory) : base(factory) { }

    private static EpisodeContentDto CreateContent() =>
        new("Nova epizoda", "Junak stiže do mosta.", new LocationDto(45.2590, 19.8580),
            new QuestionDto("Koliko lukova ima most?", [new AnswerOptionDto("Pet", true), new AnswerOptionDto("Sedam", false)]),
            45);

    private static string EpisodeUrl(Story story, int index) =>
        $"/api/games/stories/{story.Id}/episodes/{story.Episodes[index].Id}";

    private List<Episode> ReadEpisodes(Guid storyId)
    {
        using var context = Factory.CreateContext<GamesDbContext>();
        return context.Stories.Single(story => story.Id == storyId).Episodes.ToList();
    }

    private static void ShouldHoldTheNewContent(EpisodeContent content)
    {
        content.Title.Should().Be("Nova epizoda");
        content.StoryPart.Should().Be("Junak stiže do mosta.");
        content.Location.Should().Be(new Location(45.2590, 19.8580));
        content.Question!.Text.Should().Be("Koliko lukova ima most?");
        content.Question.Options.Should().Equal(new AnswerOption("Pet", true), new AnswerOption("Sedam", false));
        content.Price.Should().Be(45);
    }

    [Fact]
    public async Task Added_episode_is_stored_at_the_end_of_the_story()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");
        var story = StorySeed.CompleteDraftClockmaker;

        var response = await client.PostAsJsonAsync($"/api/games/stories/{story.Id}/episodes", CreateContent());

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var episodeId = await response.Content.ReadFromJsonAsync<Guid>(JsonOptions);
        var stored = ReadEpisodes(story.Id);
        stored.Should().HaveCount(story.Episodes.Count + 1);
        stored[^1].Id.Should().Be(episodeId);
        stored[^1].Number.Should().Be(story.Episodes.Count + 1);
        ShouldHoldTheNewContent(stored[^1].Content);
    }

    [Fact]
    public async Task Episode_without_any_content_is_stored_in_a_draft()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");
        var story = StorySeed.CompleteDraftClockmaker;

        var response = await client.PostAsJsonAsync($"/api/games/stories/{story.Id}/episodes",
            new EpisodeContentDto(null, null, null, null, null));

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var episodeId = await response.Content.ReadFromJsonAsync<Guid>(JsonOptions);
        var stored = ReadEpisodes(story.Id).Single(episode => episode.Id == episodeId);
        stored.Content.Should().Be(new EpisodeContent(null, null, null, null, null));
    }

    [Fact]
    public async Task Published_story_gets_no_new_episode()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");
        var story = StorySeed.PublishedPainter;

        var response = await client.PostAsJsonAsync($"/api/games/stories/{story.Id}/episodes", CreateContent());

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        ReadEpisodes(story.Id).Should().Equal(story.Episodes);
    }

    [Fact]
    public async Task Episode_cannot_be_added_to_an_unknown_story()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");
        using var arrangeContext = Factory.CreateContext<GamesDbContext>();
        var episodeCountBefore = arrangeContext.Set<Episode>().Count();

        var response = await client.PostAsJsonAsync($"/api/games/stories/{Guid.NewGuid()}/episodes", CreateContent());

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        using var assertContext = Factory.CreateContext<GamesDbContext>();
        assertContext.Set<Episode>().Count().Should().Be(episodeCountBefore);
    }

    [Fact]
    public async Task Anonymous_user_cannot_add_an_episode()
    {
        var client = Factory.CreateClient();

        var response = await client.PostAsJsonAsync($"/api/games/stories/{StorySeed.CompleteDraftClockmaker.Id}/episodes", CreateContent());

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Explorer_cannot_add_an_episode()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");

        var response = await client.PostAsJsonAsync($"/api/games/stories/{StorySeed.CompleteDraftClockmaker.Id}/episodes", CreateContent());

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task Edited_episode_is_stored_with_its_new_content()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");
        var story = StorySeed.CompleteDraftClockmaker;

        var response = await client.PutAsJsonAsync(EpisodeUrl(story, 1), CreateContent());

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        var stored = ReadEpisodes(story.Id);
        stored.Should().Equal(story.Episodes);
        stored[1].Number.Should().Be(2);
        ShouldHoldTheNewContent(stored[1].Content);
    }

    [Fact]
    public async Task Episode_of_a_published_story_is_not_edited_and_keeps_its_content()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");
        var story = StorySeed.PublishedPainter;
        var seeded = story.Episodes[1].Content;

        var response = await client.PutAsJsonAsync(EpisodeUrl(story, 1), CreateContent());

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        var stored = ReadEpisodes(story.Id)[1].Content;
        stored.Title.Should().Be(seeded.Title);
        stored.StoryPart.Should().Be(seeded.StoryPart);
        stored.Location.Should().Be(seeded.Location);
        stored.Question!.Text.Should().Be(seeded.Question!.Text);
        stored.Question.Options.Should().Equal(seeded.Question.Options);
        stored.Price.Should().Be(seeded.Price);
    }

    [Fact]
    public async Task Unknown_episode_cannot_be_edited()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");
        var story = StorySeed.CompleteDraftClockmaker;

        var response = await client.PutAsJsonAsync($"/api/games/stories/{story.Id}/episodes/{Guid.NewGuid()}", CreateContent());

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        ReadEpisodes(story.Id).Any(episode => episode.Content.Title == "Nova epizoda").Should().BeFalse();
    }

    [Fact]
    public async Task Anonymous_user_cannot_edit_an_episode()
    {
        var client = Factory.CreateClient();

        var response = await client.PutAsJsonAsync(EpisodeUrl(StorySeed.CompleteDraftClockmaker, 1), CreateContent());

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Explorer_cannot_edit_an_episode()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");

        var response = await client.PutAsJsonAsync(EpisodeUrl(StorySeed.CompleteDraftClockmaker, 1), CreateContent());

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task Removed_first_episode_no_longer_exists_and_the_next_one_becomes_free()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");
        var story = StorySeed.CompleteDraftClockmaker;

        var response = await client.DeleteAsync(EpisodeUrl(story, 0));

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        var stored = ReadEpisodes(story.Id);
        stored.Should().Equal(story.Episodes[1], story.Episodes[2]);
        stored.Select(episode => episode.Number).Should().Equal(1, 2);
        stored[0].Content.Price.Should().BeNull();
        stored[0].Content.Title.Should().Be(story.Episodes[1].Content.Title);
    }

    [Fact]
    public async Task Episode_of_a_published_story_is_not_removed()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");
        var story = StorySeed.PublishedPainter;

        var response = await client.DeleteAsync(EpisodeUrl(story, 1));

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        ReadEpisodes(story.Id).Should().Equal(story.Episodes);
    }

    [Fact]
    public async Task Unknown_episode_cannot_be_removed()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");
        var story = StorySeed.CompleteDraftClockmaker;

        var response = await client.DeleteAsync($"/api/games/stories/{story.Id}/episodes/{Guid.NewGuid()}");

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        ReadEpisodes(story.Id).Should().Equal(story.Episodes);
    }

    [Fact]
    public async Task Anonymous_user_cannot_remove_an_episode()
    {
        var client = Factory.CreateClient();

        var response = await client.DeleteAsync(EpisodeUrl(StorySeed.CompleteDraftClockmaker, 1));

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Explorer_cannot_remove_an_episode()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");

        var response = await client.DeleteAsync(EpisodeUrl(StorySeed.CompleteDraftClockmaker, 1));

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task Episode_moved_up_to_the_first_place_is_stored_there_without_its_price()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");
        var story = StorySeed.CompleteDraftClockmaker;

        var response = await client.PostAsJsonAsync($"{EpisodeUrl(story, 1)}/move", new MoveEpisodeDto(EpisodeMoveDirection.Up));

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        var stored = ReadEpisodes(story.Id);
        stored.Should().Equal(story.Episodes[1], story.Episodes[0], story.Episodes[2]);
        stored[0].Content.Price.Should().BeNull();
        stored[0].Content.Location.Should().Be(story.Episodes[1].Content.Location);
        stored[0].Content.Question!.Options.Should().Equal(story.Episodes[1].Content.Question!.Options);
    }

    [Fact]
    public async Task Episode_moved_down_is_stored_after_its_neighbour()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");
        var story = StorySeed.CompleteDraftClockmaker;

        var response = await client.PostAsJsonAsync($"{EpisodeUrl(story, 1)}/move",
            new MoveEpisodeDto(EpisodeMoveDirection.Down));

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        ReadEpisodes(story.Id).Should().Equal(story.Episodes[0], story.Episodes[2], story.Episodes[1]);
    }

    [Fact]
    public async Task First_episode_does_not_move_up_and_the_order_stays()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");
        var story = StorySeed.CompleteDraftClockmaker;

        var response = await client.PostAsJsonAsync($"{EpisodeUrl(story, 0)}/move", new MoveEpisodeDto(EpisodeMoveDirection.Up));

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        ReadEpisodes(story.Id).Should().Equal(story.Episodes);
    }

    [Fact]
    public async Task Unknown_episode_cannot_move()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");
        var story = StorySeed.CompleteDraftClockmaker;

        var response = await client.PostAsJsonAsync($"/api/games/stories/{story.Id}/episodes/{Guid.NewGuid()}/move", new MoveEpisodeDto(EpisodeMoveDirection.Up));

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        ReadEpisodes(story.Id).Should().Equal(story.Episodes);
    }

    [Fact]
    public async Task Anonymous_user_cannot_move_an_episode()
    {
        var client = Factory.CreateClient();

        var response = await client.PostAsJsonAsync($"{EpisodeUrl(StorySeed.CompleteDraftClockmaker, 1)}/move",
            new MoveEpisodeDto(EpisodeMoveDirection.Up));

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Explorer_cannot_move_an_episode()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");

        var response = await client.PostAsJsonAsync($"{EpisodeUrl(StorySeed.CompleteDraftClockmaker, 1)}/move",
            new MoveEpisodeDto(EpisodeMoveDirection.Up));

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }
}

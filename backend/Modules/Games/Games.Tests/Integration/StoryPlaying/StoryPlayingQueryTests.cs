using System.Globalization;
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using FluentAssertions;
using Games.Application.Challenges;
using Games.Application.ExplorerExperiences;
using Games.Application.StoryPlaying;
using Games.Domain.Challenges;
using Games.Domain.Stories;
using Games.Tests.Integration.Seeds;
using Shared.Tests;
using Xunit;

namespace Games.Tests.Integration.StoryPlaying;

public class StoryPlayingQueryTests : BaseIntegrationTest
{
    private const double MetersPerDegreeOfLatitude = Math.PI * 6_371_000 / 180;

    private static readonly Story Musician = StorySeed.RetiredMusician;

    public StoryPlayingQueryTests(GamesApiFactory factory) : base(factory) { }

    private static string PlayUrl(Story story) => $"/api/games/stories/{story.Id}/play";

    private static string PlayUrlFromMetersNorthOf(Story story, Episode episode, double meters)
    {
        var latitude = episode.Content.Location!.Latitude + meters / MetersPerDegreeOfLatitude;
        return string.Create(CultureInfo.InvariantCulture,
            $"{PlayUrl(story)}?latitude={latitude}&longitude={episode.Content.Location.Longitude}");
    }

    [Fact]
    public async Task Story_that_was_not_started_shows_only_the_schedule_and_prices_of_its_episodes()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");
        var seeded = StorySeed.PublishedPainter;

        var story = await client.GetFromJsonAsync<StoryForPlayingDto>(PlayUrl(seeded), JsonOptions);

        story!.Name.Should().Be(seeded.Name);
        story.State.Should().Be(StoryPlayState.NotStarted);
        story.Episodes.Should().Equal(
            new EpisodeForPlayingDto(seeded.Episodes[0].Id, 1, "Prazan ram", null,
                new DateTime(2026, 11, 2, 10, 0, 0, DateTimeKind.Utc), EpisodePlayState.Locked, null, null, null, null),
            new EpisodeForPlayingDto(seeded.Episodes[1].Id, 2, "Skica", 15,
                new DateTime(2026, 11, 9, 10, 0, 0, DateTimeKind.Utc), EpisodePlayState.Locked, null, null, null, null),
            new EpisodeForPlayingDto(seeded.Episodes[2].Id, 3, "Potpis", 25,
                new DateTime(2026, 11, 16, 10, 0, 0, DateTimeKind.Utc), EpisodePlayState.Locked, null, null, null, null));
        story.FinalText.Should().BeNull();
        story.XpAward.Should().BeNull();
    }

    [Fact]
    public async Task Started_story_opened_without_a_position_shows_the_unlocked_episode_without_distance_and_question_and_keeps_the_rest_hidden()
    {
        var client = Factory.CreateClientFor(StoryPlaySeed.SecondExplorersRetiredMusician.ExplorerId, "explorer");
        var unlocked = Musician.Episodes[0];

        var story = await client.GetFromJsonAsync<StoryForPlayingDto>(PlayUrl(Musician), JsonOptions);

        story!.State.Should().Be(StoryPlayState.Started);
        story.Episodes[0].State.Should().Be(EpisodePlayState.Unlocked);
        story.Episodes[0].StoryPart.Should().Be(unlocked.Content.StoryPart);
        story.Episodes[0].Location.Should().Be(
            new LocationDto(unlocked.Content.Location!.Latitude, unlocked.Content.Location.Longitude));
        story.Episodes[0].MetersToGo.Should().BeNull();
        story.Episodes[0].Question.Should().BeNull();
        story.Episodes.Skip(1).Should().OnlyContain(episode => episode.State == EpisodePlayState.Locked
            && episode.StoryPart == null && episode.Location == null && episode.MetersToGo == null && episode.Question == null);
        story.FinalText.Should().BeNull();
    }

    [Fact]
    public async Task Explorer_too_far_from_the_unlocked_episode_sees_how_many_meters_are_left_and_no_question()
    {
        var client = Factory.CreateClientFor(StoryPlaySeed.SecondExplorersRetiredMusician.ExplorerId, "explorer");

        var story = await client.GetFromJsonAsync<StoryForPlayingDto>(
            PlayUrlFromMetersNorthOf(Musician, Musician.Episodes[0], 200), JsonOptions);

        story!.Episodes[0].MetersToGo.Should().BeApproximately(150, 0.1);
        story.Episodes[0].Question.Should().BeNull();
    }

    [Fact]
    public async Task Explorer_close_to_the_unlocked_episode_sees_its_question_without_the_mark_of_the_correct_answer()
    {
        var client = Factory.CreateClientFor(StoryPlaySeed.SecondExplorersRetiredMusician.ExplorerId, "explorer");
        var question = Musician.Episodes[0].Content.Question!;

        var body = await client.GetStringAsync(PlayUrlFromMetersNorthOf(Musician, Musician.Episodes[0], 40));

        var episode = JsonSerializer.Deserialize<StoryForPlayingDto>(body, JsonOptions)!.Episodes[0];
        episode.MetersToGo.Should().Be(0);
        episode.Question!.Text.Should().Be(question.Text);
        episode.Question.Options.Should().Equal(question.Options.Select(option => option.Text));
        body.Should().NotContainEquivalentOf("correct");
    }

    [Fact]
    public async Task Finished_story_shows_its_solved_episodes_the_final_text_and_the_xp_without_coins_from_anywhere()
    {
        var client = Factory.CreateClientFor(StoryPlaySeed.FinishedPainter.ExplorerId, "explorer");
        var seeded = StorySeed.PublishedPainter;
        var award = ExplorerExperienceSeed.FinishedPainterAward;

        var story = await client.GetFromJsonAsync<StoryForPlayingDto>(PlayUrl(seeded), JsonOptions);

        story!.State.Should().Be(StoryPlayState.Finished);
        story.Episodes.Should().OnlyContain(episode => episode.State == EpisodePlayState.Solved && episode.Location != null);
        story.Episodes.Select(episode => episode.StoryPart).Should().Equal(seeded.Episodes.Select(episode => episode.Content.StoryPart));
        story.FinalText.Should().Be(seeded.FinalText);
        story.XpAward.Should().Be(XpAwardDto.From(seeded.Xp, award.TotalBefore, award.TotalAfter, 0));
    }

    [Fact]
    public async Task Retired_story_is_shown_to_the_explorer_who_started_it()
    {
        var client = Factory.CreateClientFor(StoryPlaySeed.SecondExplorersRetiredMusician.ExplorerId, "explorer");

        var response = await client.GetAsync(PlayUrl(Musician));

        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task Retired_story_is_not_found_by_an_explorer_who_did_not_start_it()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");

        var response = await client.GetAsync(PlayUrl(Musician));

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task List_holds_the_published_stories_and_only_the_other_stories_the_explorer_started()
    {
        var play = StoryPlaySeed.SecondExplorersRetiredMusician;
        var client = Factory.CreateClientFor(play.ExplorerId, "explorer");

        var stories = await client.GetFromJsonAsync<List<AvailableStoryDto>>("/api/games/stories/available", JsonOptions);

        var expected = StorySeed.All
            .Where(story => story.Status == ChallengeStatus.Published || story.Id == play.StoryId)
            .OrderByDescending(story => story.FirstPublishedAt)
            .Select(story => new AvailableStoryDto(story.Id, story.Name, story.Episodes.Count, 0,
                story.Id == play.StoryId ? StoryPlayState.Started : StoryPlayState.NotStarted));
        stories.Should().Equal(expected);
    }

    [Fact]
    public async Task List_shows_the_progress_of_a_finished_story()
    {
        var client = Factory.CreateClientFor(StoryPlaySeed.FinishedPainter.ExplorerId, "explorer");
        var seeded = StorySeed.PublishedPainter;

        var stories = await client.GetFromJsonAsync<List<AvailableStoryDto>>("/api/games/stories/available", JsonOptions);

        stories.Should().Contain(new AvailableStoryDto(seeded.Id, seeded.Name, 3, 3, StoryPlayState.Finished));
    }

    [Fact]
    public async Task Anonymous_user_cannot_open_a_story()
    {
        var client = Factory.CreateClient();

        var response = await client.GetAsync(PlayUrl(StorySeed.PublishedPainter));

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Administrator_cannot_open_a_story_for_playing()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");

        var response = await client.GetAsync(PlayUrl(StorySeed.PublishedPainter));

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }
}

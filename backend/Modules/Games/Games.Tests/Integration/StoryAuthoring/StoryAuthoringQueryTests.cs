using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using Games.Application.Challenges;
using Games.Application.Quizzes;
using Games.Application.StoryAuthoring;
using Games.Domain.Challenges;
using Games.Tests.Integration.Seeds;
using Shared.Tests;
using Xunit;

namespace Games.Tests.Integration.StoryAuthoring;

public class StoryAuthoringQueryTests : BaseIntegrationTest
{
    public StoryAuthoringQueryTests(GamesApiFactory factory) : base(factory) { }

    [Fact]
    public async Task Administrator_sees_every_story_with_its_status_and_episode_count_newest_first()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");

        var stories = await client.GetFromJsonAsync<List<StorySummaryDto>>("/api/games/stories", JsonOptions);

        // The database keeps microseconds, so stories created within the same one are ordered by their ID.
        var expected = StorySeed.All
            .OrderByDescending(story => story.CreatedAt.Ticks / TimeSpan.TicksPerMicrosecond)
            .ThenBy(story => story.Id)
            .Select(story => new StorySummaryDto(story.Id, story.Name, story.Status, story.Episodes.Count));
        stories.Should().Equal(expected);
    }

    [Fact]
    public async Task Administrator_sees_a_draft_with_its_episodes_in_order_and_their_release_days()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");
        var seeded = StorySeed.CompleteDraftClockmaker;

        var story = await client.GetFromJsonAsync<StoryDto>($"/api/games/stories/{seeded.Id}", JsonOptions);

        var releaseDays = new[] { 0, 3, 6 };
        var expectedEpisodes = seeded.Episodes.Select((episode, index) => new EpisodeDto(
            episode.Id,
            index + 1,
            episode.Content.Title,
            episode.Content.StoryPart,
            new LocationDto(episode.Content.Location!.Latitude, episode.Content.Location.Longitude),
            new QuestionDto(
                episode.Content.Question!.Text,
                episode.Content.Question.Options.Select(option => new AnswerOptionDto(option.Text, option.IsCorrect)).ToList()),
            episode.Content.Price,
            [],
            releaseDays[index],
            null));
        story!.Name.Should().Be(seeded.Name);
        story.FinalText.Should().Be(seeded.FinalText);
        story.Status.Should().Be(ChallengeStatus.Draft);
        story.FirstPublishedAt.Should().BeNull();
        story.MissingForPublishing.Should().BeEmpty();
        story.TotalPrice.Should().Be(50);
        story.Episodes.Should().BeEquivalentTo(expectedEpisodes,
            options => options.ComparingRecordsByMembers().WithStrictOrdering());
    }

    [Fact]
    public async Task Administrator_sees_what_an_incomplete_draft_and_its_episode_lack()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");

        var story = await client.GetFromJsonAsync<StoryDto>($"/api/games/stories/{StorySeed.IncompleteDraftFerryman.Id}", JsonOptions);

        // Too few episodes, no final text, and the second episode without its location and price.
        story!.MissingForPublishing.Should().HaveCount(4);
        story.Episodes[0].MissingParts.Should().BeEmpty();
        story.Episodes[1].MissingParts.Should().Equal("location", "price");
    }

    [Fact]
    public async Task Administrator_sees_the_exact_release_moments_of_a_published_story()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");

        var story = await client.GetFromJsonAsync<StoryDto>($"/api/games/stories/{StorySeed.PublishedPainter.Id}", JsonOptions);

        story!.Episodes.Select(episode => episode.ReleaseMoment).Should().Equal(
            new DateTime(2026, 11, 2, 10, 0, 0, DateTimeKind.Utc),
            new DateTime(2026, 11, 9, 10, 0, 0, DateTimeKind.Utc),
            new DateTime(2026, 11, 16, 10, 0, 0, DateTimeKind.Utc));
    }

    [Fact]
    public async Task Available_coins_are_the_xp_of_published_challenges_only()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");

        var story = await client.GetFromJsonAsync<StoryDto>($"/api/games/stories/{StorySeed.CompleteDraftClockmaker.Id}", JsonOptions);

        var expected = QuizSeed.All.Where(quiz => quiz.Status == ChallengeStatus.Published).Sum(quiz => quiz.Xp)
            + LocationChallengeSeed.All.Where(challenge => challenge.Status == ChallengeStatus.Published).Sum(challenge => challenge.Xp)
            + SocialChallengeSeed.All.Where(challenge => challenge.Status == ChallengeStatus.Published).Sum(challenge => challenge.Xp)
            + GroupHuntSeed.All.Where(hunt => hunt.Status == ChallengeStatus.Published).Sum(hunt => hunt.Xp);
        story!.AvailableCoins.Should().Be(expected);
    }

    [Fact]
    public async Task Unknown_story_is_not_found()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");

        var response = await client.GetAsync($"/api/games/stories/{Guid.NewGuid()}");

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task Explorer_cannot_see_a_story_with_its_correct_answers()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");

        var response = await client.GetAsync($"/api/games/stories/{StorySeed.CompleteDraftClockmaker.Id}");

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }
}

using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using Games.Application.StoryStatistics;
using Games.Domain.Stories;
using Games.Tests.Integration.Seeds;
using Shared.Tests;
using Xunit;

namespace Games.Tests.Integration.StoryStatistics;

public class StoryStatisticsQueryTests : BaseIntegrationTest
{
    public StoryStatisticsQueryTests(GamesApiFactory factory) : base(factory) { }

    private static string StatisticsUrl(Story story) => $"/api/games/stories/{story.Id}/statistics";

    [Fact]
    public async Task Administrator_sees_the_results_of_a_finished_and_abandoned_story_without_the_plays_of_other_stories()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");
        var seeded = StorySeed.PublishedPainter;

        var statistics = await client.GetFromJsonAsync<StoryStatisticsDto>(StatisticsUrl(seeded), JsonOptions);

        var plays = StoryPlaySeed.All.Where(play => play.StoryId == seeded.Id).ToList();
        var finished = plays.Where(play => play.FinishedAt != null).ToList();
        var unlockedIds = plays.SelectMany(play => play.Episodes).Select(episode => episode.EpisodeId).ToList();
        var solvedIds = plays.SelectMany(play => play.Episodes)
            .Where(episode => episode.SolvedAt != null).Select(episode => episode.EpisodeId).ToList();
        statistics!.StoryName.Should().Be(seeded.Name);
        statistics.StartedCount.Should().Be(plays.Count);
        statistics.FinishedCount.Should().Be(finished.Count);
        statistics.FinishedPercentage.Should().BeApproximately(100.0 * finished.Count / plays.Count, 0.001);
        statistics.SpentCoins.Should().Be(
            unlockedIds.Sum(id => seeded.Episodes.Single(episode => episode.Id == id).Content.Price ?? 0));
        statistics.AverageDuration.Should().Be(
            StoryPlaySeed.FinishedPainter.FinishedAt!.Value - StoryPlaySeed.FinishedPainter.StartedAt);
        statistics.Episodes.Select(episode => episode.Number).Should().Equal(1, 2, 3);
        statistics.Episodes.Select(episode => episode.Title).Should().Equal(
            seeded.Episodes.Select(episode => episode.Content.Title));
        statistics.Episodes.Select(episode => episode.UnlockedCount).Should().Equal(
            seeded.Episodes.Select(episode => unlockedIds.Count(id => id == episode.Id)));
        statistics.Episodes.Select(episode => episode.SolvedCount).Should().Equal(
            seeded.Episodes.Select(episode => solvedIds.Count(id => id == episode.Id)));
        // The deadlines of all seeded plays have passed, so each unfinished one was abandoned at the
        // episode after its last solved one.
        statistics.Episodes.Select(episode => episode.AbandonedCount).Should().Equal(
            seeded.Episodes.Select(episode => plays.Count(play => play.FinishedAt == null
                && play.Episodes.Count(unlocked => unlocked.SolvedAt != null) == episode.Number - 1)));
        statistics.Episodes.Select(episode => episode.IsHighlighted).Should().Equal(false, true, false);
    }

    [Fact]
    public async Task Statistics_of_a_retired_story_are_shown()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");

        var statistics = await client.GetFromJsonAsync<StoryStatisticsDto>(StatisticsUrl(StorySeed.RetiredMusician), JsonOptions);

        statistics!.StartedCount.Should().Be(StoryPlaySeed.All.Count(play => play.StoryId == StorySeed.RetiredMusician.Id));
    }

    [Fact]
    public async Task Statistics_of_a_draft_are_not_found()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");

        var response = await client.GetAsync(StatisticsUrl(StorySeed.CompleteDraftClockmaker));

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task Statistics_of_an_unknown_story_are_not_found()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");

        var response = await client.GetAsync($"/api/games/stories/{Guid.NewGuid()}/statistics");

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task Anonymous_user_cannot_see_the_statistics_of_a_story()
    {
        var client = Factory.CreateClient();

        var response = await client.GetAsync(StatisticsUrl(StorySeed.PublishedPainter));

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Explorer_cannot_see_the_statistics_of_a_story()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");

        var response = await client.GetAsync(StatisticsUrl(StorySeed.PublishedPainter));

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }
}

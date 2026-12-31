using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using Games.Application.Challenges;
using Games.Application.StoryPlaying;
using Games.Domain.CoinAccounts;
using Games.Domain.ExplorerExperiences;
using Games.Domain.Stories;
using Games.Domain.StoryPlays;
using Games.Infrastructure.Persistence;
using Games.Tests.Integration.Seeds;
using Microsoft.EntityFrameworkCore;
using Shared.Tests;
using Xunit;

namespace Games.Tests.Integration.StoryPlaying;

public class StoryPlayingCommandTests : BaseIntegrationTest
{
    // Every seeded question has its correct answer option first.
    private const int CorrectOption = 0;
    private const int WrongOption = 1;

    private static readonly Story Painter = StorySeed.PublishedPainter;

    public StoryPlayingCommandTests(GamesApiFactory factory) : base(factory) { }

    private static string StartUrl(Story story) => $"/api/games/stories/{story.Id}/start";

    private static string UnlockUrl(Story story, Episode episode) =>
        $"/api/games/stories/{story.Id}/episodes/{episode.Id}/unlock";

    private static string SolveUrl(Story story, Episode episode) =>
        $"/api/games/stories/{story.Id}/episodes/{episode.Id}/solve";

    private static SolveEpisodeDto AtPlaceOf(Episode episode, int optionIndex) =>
        new(new LocationDto(episode.Content.Location!.Latitude, episode.Content.Location.Longitude), optionIndex);

    [Fact]
    public async Task Started_story_is_stored_with_its_first_episode_unlocked()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");

        var response = await client.PostAsync(StartUrl(Painter), null);

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var playId = await response.Content.ReadFromJsonAsync<Guid>(JsonOptions);
        var stored = ReadPlay(playId);
        stored.StoryId.Should().Be(Painter.Id);
        stored.ExplorerId.Should().Be(WellKnownUsers.Explorer);
        stored.StartedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromMinutes(1));
        stored.FinishedAt.Should().BeNull();
        stored.Episodes.Should().ContainSingle().Which.EpisodeId.Should().Be(Painter.Episodes[0].Id);
    }

    [Fact]
    public async Task Started_story_cannot_be_started_again_and_one_play_remains()
    {
        var seeded = StoryPlaySeed.PainterReadyToUnlockSecondEpisode;
        var client = Factory.CreateClientFor(seeded.ExplorerId, "explorer");

        var response = await client.PostAsync(StartUrl(Painter), null);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        using var assertContext = Factory.CreateContext<GamesDbContext>();
        assertContext.StoryPlays
            .Where(play => play.StoryId == Painter.Id && play.ExplorerId == seeded.ExplorerId)
            .Select(play => play.Id)
            .Should().Equal(seeded.Id);
    }

    [Fact]
    public async Task Unknown_story_cannot_be_started()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");
        var unknownStoryId = Guid.NewGuid();

        var response = await client.PostAsync($"/api/games/stories/{unknownStoryId}/start", null);

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        using var assertContext = Factory.CreateContext<GamesDbContext>();
        assertContext.StoryPlays.Any(play => play.StoryId == unknownStoryId).Should().BeFalse();
    }

    [Fact]
    public async Task Anonymous_user_cannot_start_a_story()
    {
        var client = Factory.CreateClient();

        var response = await client.PostAsync(StartUrl(Painter), null);

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Administrator_cannot_start_a_story()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");

        var response = await client.PostAsync(StartUrl(Painter), null);

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task Unlocked_episode_is_stored_and_exactly_its_price_is_spent_while_the_total_xp_stays_the_same()
    {
        var play = StoryPlaySeed.PainterReadyToUnlockSecondEpisode;
        var account = CoinAccountSeed.AccountOfExplorerWithRecordedTotalXp;
        var client = Factory.CreateClientFor(play.ExplorerId, "explorer");

        var response = await client.PostAsync(UnlockUrl(Painter, Painter.Episodes[1]), null);

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        var stored = ReadPlay(play.Id);
        stored.Episodes.Select(episode => episode.EpisodeId).Should().Equal(Painter.Episodes[0].Id, Painter.Episodes[1].Id);
        stored.Episodes[1].UnlockedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromMinutes(1));
        stored.Episodes[1].SolvedAt.Should().BeNull();
        var added = ReadAccount(play.ExplorerId)!.Changes
            .ExceptBy(account.Changes.Select(change => change.Id), change => change.Id)
            .Should().ContainSingle().Subject;
        added.Amount.Should().Be(-15);
        added.Reason.Should().Be(new CoinReason(CoinReasonKind.UnlockedEpisode, "Slikar bez potpisa: Skica"));
        ReadTotalXp(play.ExplorerId).Should().Be(ExplorerExperienceSeed.ExperienceOfExplorerWithRecordedTotalXp.TotalXp);
    }

    [Fact]
    public async Task Explorer_with_earlier_xp_but_no_coin_account_unlocks_an_episode_from_the_starting_balance()
    {
        var play = StoryPlaySeed.PainterReadyToUnlockSecondEpisodeWithoutCoinAccount;
        var client = Factory.CreateClientFor(play.ExplorerId, "explorer");
        var earnedBefore = ChallengeProgressSeed.All
            .Where(progress => progress.TouristId == play.ExplorerId)
            .Sum(progress => progress.EarnedXp);

        var response = await client.PostAsync(UnlockUrl(Painter, Painter.Episodes[1]), null);

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        ReadPlay(play.Id).Episodes.Should().HaveCount(2);
        ReadAccount(play.ExplorerId)!.Changes.Select(change => (change.Amount, change.Reason.Kind)).Should().BeEquivalentTo(new[]
        {
            (earnedBefore, CoinReasonKind.StartingBalance),
            (-15, CoinReasonKind.UnlockedEpisode)
        });
    }

    [Fact]
    public async Task Episode_unlocked_twice_is_rejected_the_second_time_and_neither_the_play_nor_the_coins_change()
    {
        var play = StoryPlaySeed.PainterWithLastEpisodeUnlocked;
        var account = CoinAccountSeed.AccountOfExplorerAtLastEpisodeOfPainter;
        var client = Factory.CreateClientFor(play.ExplorerId, "explorer");

        var response = await client.PostAsync(UnlockUrl(Painter, Painter.Episodes[2]), null);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        ReadPlay(play.Id).Episodes.Select(episode => episode.Id).Should().Equal(play.Episodes.Select(episode => episode.Id));
        ReadAccount(play.ExplorerId)!.Changes.Select(change => change.Id)
            .Should().BeEquivalentTo(account.Changes.Select(change => change.Id));
    }

    [Fact]
    public async Task Episode_of_a_story_that_was_not_started_cannot_be_unlocked()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");

        var response = await client.PostAsync(UnlockUrl(Painter, Painter.Episodes[1]), null);

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        HasPlay(Painter, WellKnownUsers.Explorer).Should().BeFalse();
        ReadAccount(WellKnownUsers.Explorer).Should().BeNull();
    }

    [Fact]
    public async Task Anonymous_user_cannot_unlock_an_episode()
    {
        var client = Factory.CreateClient();

        var response = await client.PostAsync(UnlockUrl(Painter, Painter.Episodes[1]), null);

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Administrator_cannot_unlock_an_episode()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");

        var response = await client.PostAsync(UnlockUrl(Painter, Painter.Episodes[1]), null);

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task Solved_episode_is_stored_with_its_time_and_the_story_is_not_finished_before_the_last_one()
    {
        var play = StoryPlaySeed.SecondExplorersRetiredMusician;
        var episode = StorySeed.RetiredMusician.Episodes[0];
        var client = Factory.CreateClientFor(play.ExplorerId, "explorer");

        var response = await client.PostAsJsonAsync(SolveUrl(StorySeed.RetiredMusician, episode),
            AtPlaceOf(episode, CorrectOption), JsonOptions);

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        var stored = ReadPlay(play.Id);
        stored.Episodes.Should().ContainSingle()
            .Which.SolvedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromMinutes(1));
        stored.FinishedAt.Should().BeNull();
        stored.XpAward.Should().BeNull();
    }

    [Fact]
    public async Task Solved_last_episode_finishes_the_story_and_stores_its_xp_without_changing_the_coins()
    {
        var play = StoryPlaySeed.PainterWithLastEpisodeUnlocked;
        var account = CoinAccountSeed.AccountOfExplorerAtLastEpisodeOfPainter;
        var totalBefore = ExplorerExperienceSeed.ExperienceOfExplorerAtLastEpisodeOfPainter.TotalXp;
        var episode = Painter.Episodes[2];
        var client = Factory.CreateClientFor(play.ExplorerId, "explorer");

        var response = await client.PostAsJsonAsync(SolveUrl(Painter, episode), AtPlaceOf(episode, CorrectOption), JsonOptions);

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        var stored = ReadPlay(play.Id);
        stored.Episodes[2].SolvedAt.Should().NotBeNull();
        stored.FinishedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromMinutes(1));
        stored.XpAward.Should().Be(XpAward.WithoutCoins(Painter.Xp, totalBefore, totalBefore + Painter.Xp));
        ReadTotalXp(play.ExplorerId).Should().Be(totalBefore + Painter.Xp);
        ReadAccount(play.ExplorerId)!.Changes.Select(change => change.Id)
            .Should().BeEquivalentTo(account.Changes.Select(change => change.Id));
    }

    [Fact]
    public async Task Wrong_answer_to_the_last_episode_leaves_it_unsolved_and_brings_no_xp()
    {
        var play = StoryPlaySeed.PainterWithLastEpisodeUnlocked;
        var account = CoinAccountSeed.AccountOfExplorerAtLastEpisodeOfPainter;
        var episode = Painter.Episodes[2];
        var client = Factory.CreateClientFor(play.ExplorerId, "explorer");

        var response = await client.PostAsJsonAsync(SolveUrl(Painter, episode), AtPlaceOf(episode, WrongOption), JsonOptions);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        var stored = ReadPlay(play.Id);
        stored.Episodes[2].SolvedAt.Should().BeNull();
        stored.FinishedAt.Should().BeNull();
        ReadTotalXp(play.ExplorerId).Should().Be(ExplorerExperienceSeed.ExperienceOfExplorerAtLastEpisodeOfPainter.TotalXp);
        ReadAccount(play.ExplorerId)!.Changes.Select(change => change.Id)
            .Should().BeEquivalentTo(account.Changes.Select(change => change.Id));
    }

    [Fact]
    public async Task Episode_of_a_story_that_was_not_started_cannot_be_solved()
    {
        var episode = Painter.Episodes[0];
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");

        var response = await client.PostAsJsonAsync(SolveUrl(Painter, episode), AtPlaceOf(episode, CorrectOption), JsonOptions);

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        HasPlay(Painter, WellKnownUsers.Explorer).Should().BeFalse();
    }

    [Fact]
    public async Task Anonymous_user_cannot_solve_an_episode()
    {
        var episode = Painter.Episodes[0];
        var client = Factory.CreateClient();

        var response = await client.PostAsJsonAsync(SolveUrl(Painter, episode), AtPlaceOf(episode, CorrectOption), JsonOptions);

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Administrator_cannot_solve_an_episode()
    {
        var episode = Painter.Episodes[0];
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");

        var response = await client.PostAsJsonAsync(SolveUrl(Painter, episode), AtPlaceOf(episode, CorrectOption), JsonOptions);

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    private StoryPlay ReadPlay(Guid playId)
    {
        using var context = Factory.CreateContext<GamesDbContext>();
        return context.StoryPlays.AsNoTracking().Single(play => play.Id == playId);
    }

    private bool HasPlay(Story story, Guid explorerId)
    {
        using var context = Factory.CreateContext<GamesDbContext>();
        return context.StoryPlays.Any(play => play.StoryId == story.Id && play.ExplorerId == explorerId);
    }

    private CoinAccount? ReadAccount(Guid explorerId)
    {
        using var context = Factory.CreateContext<GamesDbContext>();
        return context.CoinAccounts.AsNoTracking().SingleOrDefault(account => account.TouristId == explorerId);
    }

    private int ReadTotalXp(Guid explorerId)
    {
        using var context = Factory.CreateContext<GamesDbContext>();
        return context.ExplorerExperiences.Single(experience => experience.TouristId == explorerId).TotalXp;
    }
}

using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using Games.Application.Challenges;
using Games.Domain.CoinAccounts;
using Games.Domain.ExplorerExperiences;
using Games.Domain.SocialChallenges;
using Games.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Games.Tests.Integration.Seeds;
using Shared.Tests;
using Xunit;

namespace Games.Tests.Integration.SocialChallengeSolving;

public class SocialChallengeSolvingCommandTests : BaseIntegrationTest
{
    private static readonly LocationDto AtRiversidePicnic = new(45.2551, 19.8547);

    public SocialChallengeSolvingCommandTests(GamesApiFactory factory) : base(factory) { }

    [Fact]
    public async Task Explorer_in_range_within_the_window_starts_a_run_of_the_social_challenge()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.SecondExplorer, "explorer");
        var challenge = SocialChallengeSeed.PublishedOpenNowCityPark;
        using var arrangeContext = Factory.CreateContext<GamesDbContext>();
        var runCountBefore = arrangeContext.Set<SocialChallengeRun>().Count();

        var response = await client.PostAsJsonAsync($"/api/games/social-challenges/{challenge.Id}/activate",
            new LocationDto(challenge.Location!.Latitude, challenge.Location.Longitude), JsonOptions);

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        using var assertContext = Factory.CreateContext<GamesDbContext>();
        assertContext.Set<SocialChallengeRun>().Count().Should().Be(runCountBefore + 1);
        var stored = assertContext.Set<SocialChallenge>().AsNoTracking().Single(stored => stored.Id == challenge.Id);
        stored.ActiveRun!.Participants.Select(participant => participant.TouristId)
            .Should().BeEquivalentTo([WellKnownUsers.SecondExplorer]);
    }

    [Fact]
    public async Task Check_with_enough_active_explorers_solves_the_social_challenge_and_awards_xp_to_each_of_them()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.SecondExplorer, "explorer");
        var challenge = SocialChallengeSeed.PublishedOpenNowFountainWithFullRun;

        var response = await client.PostAsJsonAsync($"/api/games/social-challenges/{challenge.Id}/check-position",
            new LocationDto(challenge.Location!.Latitude, challenge.Location.Longitude), JsonOptions);

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        using var assertContext = Factory.CreateContext<GamesDbContext>();
        var progresses = assertContext.ChallengeProgresses.Where(progress => progress.ChallengeId == challenge.Id).ToList();
        progresses.Select(progress => progress.TouristId)
            .Should().BeEquivalentTo(challenge.ActiveRun!.Participants.Select(participant => participant.TouristId));
        progresses.Should().OnlyContain(progress => progress.IsSolved() && progress.EarnedXp == challenge.Xp);
        assertContext.Set<SocialChallenge>().AsNoTracking().Single(stored => stored.Id == challenge.Id)
            .ActiveRun.Should().BeNull();
    }

    [Fact]
    public async Task Explorers_without_a_recorded_total_xp_who_solve_a_social_challenge_together_each_get_one_of_their_own_earned_xp_plus_the_award_recorded_in_their_progress()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.SecondExplorer, "explorer");
        var challenge = SocialChallengeSeed.PublishedOpenNowFountainWithFullRun;
        var earnedBefore = challenge.ActiveRun!.Participants.ToDictionary(
            participant => participant.TouristId,
            participant => ChallengeProgressSeed.All
                .Where(progress => progress.TouristId == participant.TouristId)
                .Sum(progress => progress.EarnedXp));

        var response = await client.PostAsJsonAsync($"/api/games/social-challenges/{challenge.Id}/check-position",
            new LocationDto(challenge.Location!.Latitude, challenge.Location.Longitude), JsonOptions);

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        using var assertContext = Factory.CreateContext<GamesDbContext>();
        assertContext.ExplorerExperiences
            .Where(experience => earnedBefore.Keys.Contains(experience.TouristId))
            .ToDictionary(experience => experience.TouristId, experience => experience.TotalXp)
            .Should().BeEquivalentTo(earnedBefore.ToDictionary(
                entry => entry.Key,
                entry => entry.Value + challenge.Xp));
        assertContext.ChallengeProgresses
            .Where(progress => progress.ChallengeId == challenge.Id)
            .ToDictionary(progress => progress.TouristId, progress => progress.LastXpAward)
            .Should().BeEquivalentTo(earnedBefore.ToDictionary(
                entry => entry.Key,
                entry => (XpAward?)new XpAward(challenge.Xp, entry.Value, entry.Value + challenge.Xp)));
    }

    [Fact]
    public async Task Explorer_with_a_recorded_total_xp_who_solves_a_social_challenge_gets_exactly_the_award_added_to_it_and_no_second_total_is_stored()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.SecondExplorer, "explorer");
        var challenge = SocialChallengeSeed.PublishedOpenNowLakeWithFullRunOfExplorerWithRecordedTotalXp;
        var totalBefore = ExplorerExperienceSeed.ExperienceOfExplorerWithRecordedTotalXp.TotalXp;

        var response = await client.PostAsJsonAsync($"/api/games/social-challenges/{challenge.Id}/check-position",
            new LocationDto(challenge.Location!.Latitude, challenge.Location.Longitude), JsonOptions);

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        using var assertContext = Factory.CreateContext<GamesDbContext>();
        var experience = assertContext.ExplorerExperiences
            .Where(stored => stored.TouristId == ExplorerExperienceSeed.ExplorerWithRecordedTotalXp)
            .Should().ContainSingle().Subject;
        experience.TotalXp.Should().Be(totalBefore + challenge.Xp);
        assertContext.ChallengeProgresses
            .Single(progress => progress.ChallengeId == challenge.Id
                && progress.TouristId == ExplorerExperienceSeed.ExplorerWithRecordedTotalXp)
            .LastXpAward.Should().Be(new XpAward(challenge.Xp, totalBefore, totalBefore + challenge.Xp));
    }

    [Fact]
    public async Task Position_check_in_a_social_challenge_that_is_no_longer_published_is_rejected_and_no_progress_is_stored()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.SecondExplorer, "explorer");
        var challenge = SocialChallengeSeed.RetiredWinterSkating;
        using var arrangeContext = Factory.CreateContext<GamesDbContext>();
        var progressCountBefore = arrangeContext.ChallengeProgresses.Count();

        var response = await client.PostAsJsonAsync($"/api/games/social-challenges/{challenge.Id}/check-position",
            new LocationDto(challenge.Location!.Latitude, challenge.Location.Longitude), JsonOptions);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        using var assertContext = Factory.CreateContext<GamesDbContext>();
        assertContext.ChallengeProgresses.Count().Should().Be(progressCountBefore);
    }

    [Fact]
    public async Task Activation_of_a_social_challenge_the_explorer_already_solved_is_rejected_and_no_run_starts()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");
        using var arrangeContext = Factory.CreateContext<GamesDbContext>();
        var runCountBefore = arrangeContext.Set<SocialChallengeRun>().Count();

        var response = await client.PostAsJsonAsync(
            $"/api/games/social-challenges/{SocialChallengeSeed.PublishedRiversidePicnic.Id}/activate",
            AtRiversidePicnic, JsonOptions);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        using var assertContext = Factory.CreateContext<GamesDbContext>();
        assertContext.Set<SocialChallengeRun>().Count().Should().Be(runCountBefore);
    }

    [Fact]
    public async Task Activation_of_a_social_challenge_that_does_not_exist_is_rejected_and_no_run_starts()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.SecondExplorer, "explorer");
        using var arrangeContext = Factory.CreateContext<GamesDbContext>();
        var runCountBefore = arrangeContext.Set<SocialChallengeRun>().Count();

        var response = await client.PostAsJsonAsync($"/api/games/social-challenges/{Guid.NewGuid()}/activate",
            AtRiversidePicnic, JsonOptions);

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        using var assertContext = Factory.CreateContext<GamesDbContext>();
        assertContext.Set<SocialChallengeRun>().Count().Should().Be(runCountBefore);
    }

    [Fact]
    public async Task Anonymous_user_cannot_activate_a_social_challenge()
    {
        var client = Factory.CreateClient();

        var response = await client.PostAsJsonAsync(
            $"/api/games/social-challenges/{SocialChallengeSeed.PublishedRiversidePicnic.Id}/activate",
            AtRiversidePicnic, JsonOptions);

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Administrator_cannot_activate_a_social_challenge()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");

        var response = await client.PostAsJsonAsync(
            $"/api/games/social-challenges/{SocialChallengeSeed.PublishedRiversidePicnic.Id}/activate",
            AtRiversidePicnic, JsonOptions);

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task Position_check_for_a_social_challenge_that_does_not_exist_is_rejected_and_no_progress_is_stored()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.SecondExplorer, "explorer");
        using var arrangeContext = Factory.CreateContext<GamesDbContext>();
        var progressCountBefore = arrangeContext.ChallengeProgresses.Count();

        var response = await client.PostAsJsonAsync($"/api/games/social-challenges/{Guid.NewGuid()}/check-position",
            AtRiversidePicnic, JsonOptions);

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        using var assertContext = Factory.CreateContext<GamesDbContext>();
        assertContext.ChallengeProgresses.Count().Should().Be(progressCountBefore);
    }

    [Fact]
    public async Task Anonymous_user_cannot_check_a_position_in_a_social_challenge()
    {
        var client = Factory.CreateClient();

        var response = await client.PostAsJsonAsync(
            $"/api/games/social-challenges/{SocialChallengeSeed.PublishedRiversidePicnic.Id}/check-position",
            AtRiversidePicnic, JsonOptions);

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Administrator_cannot_check_a_position_in_a_social_challenge()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");

        var response = await client.PostAsJsonAsync(
            $"/api/games/social-challenges/{SocialChallengeSeed.PublishedRiversidePicnic.Id}/check-position",
            AtRiversidePicnic, JsonOptions);

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task Every_explorer_who_solves_a_social_challenge_together_gets_its_coins_on_their_own_account()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.SecondExplorer, "explorer");
        var challenge = SocialChallengeSeed.PublishedOpenNowFountainWithFullRun;
        var solverIds = challenge.ActiveRun!.Participants.Select(participant => participant.TouristId).ToList();

        var response = await client.PostAsJsonAsync($"/api/games/social-challenges/{challenge.Id}/check-position",
            new LocationDto(challenge.Location!.Latitude, challenge.Location.Longitude), JsonOptions);

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        using var assertContext = Factory.CreateContext<GamesDbContext>();
        assertContext.CoinAccounts
            .Where(account => solverIds.Contains(account.TouristId))
            .ToList()
            .Select(account => (account.TouristId, Earned: account.Changes
                .Where(change => change.Reason == new CoinReason(CoinReasonKind.Challenge, challenge.Name))
                .Sum(change => change.Amount)))
            .Should().BeEquivalentTo(solverIds.Select(solverId => (solverId, challenge.Xp)));
    }
}

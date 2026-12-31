using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using Games.Application.Challenges;
using Games.Domain.CoinAccounts;
using Games.Domain.GroupHuntRuns;
using Games.Infrastructure.Persistence;
using Games.Tests.Integration.Seeds;
using Microsoft.EntityFrameworkCore;
using Shared.Tests;
using Xunit;

namespace Games.Tests.Integration.GroupHuntPlaying;

public class GroupHuntPlayingCommandTests : BaseIntegrationTest
{
    private static readonly LocationDto AtFirstCityCenterStation = new(
        GroupHuntSeed.PublishedCityCenter.Stations[0].Location!.Latitude,
        GroupHuntSeed.PublishedCityCenter.Stations[0].Location!.Longitude);
    private static readonly LocationDto AtLastDanubeParkStation = new(
        GroupHuntSeed.PublishedDanubeParkWithoutWaitingRoom.Stations[2].Location!.Latitude,
        GroupHuntSeed.PublishedDanubeParkWithoutWaitingRoom.Stations[2].Location!.Longitude);

    public GroupHuntPlayingCommandTests(GamesApiFactory factory) : base(factory) { }

    private GroupHuntRun ReadRun(Guid runId)
    {
        using var context = Factory.CreateContext<GamesDbContext>();
        return context.GroupHuntRuns.AsNoTracking().Single(run => run.Id == runId);
    }

    private int? ReadTotalXp(Guid touristId)
    {
        using var context = Factory.CreateContext<GamesDbContext>();
        return context.ExplorerExperiences.AsNoTracking()
            .SingleOrDefault(experience => experience.TouristId == touristId)?.TotalXp;
    }

    private IReadOnlyList<CoinChange> ReadCoinChanges(Guid touristId)
    {
        using var context = Factory.CreateContext<GamesDbContext>();
        return context.CoinAccounts.AsNoTracking().Single(account => account.TouristId == touristId).Changes;
    }

    [Fact]
    public async Task Arrival_within_the_radius_of_the_active_station_is_stored()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");
        var run = GroupHuntRunSeed.CityCenterGroupOfDemoExplorerAndExplorer;

        var response = await client.PostAsJsonAsync($"/api/games/group-hunt-runs/{run.Id}/check-in",
            AtFirstCityCenterStation, JsonOptions);

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        ReadRun(run.Id).Arrivals.Select(arrival => arrival.TouristId).Should().Equal(WellKnownUsers.Explorer);
    }

    [Fact]
    public async Task Arrival_outside_the_radius_of_the_active_station_is_rejected_and_nothing_is_stored()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");
        var run = GroupHuntRunSeed.CityCenterGroupOfDemoExplorerAndExplorer;

        var response = await client.PostAsJsonAsync($"/api/games/group-hunt-runs/{run.Id}/check-in",
            new LocationDto(AtFirstCityCenterStation.Latitude + 0.002, AtFirstCityCenterStation.Longitude), JsonOptions);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        ReadRun(run.Id).Arrivals.Should().BeEmpty();
    }

    [Fact]
    public async Task Arrival_that_finds_a_station_stores_the_next_station_with_its_clues_and_no_arrivals()
    {
        var client = Factory.CreateClientFor(GroupHuntRunSeed.MemberNotYetAtFirstStation, "explorer");
        var run = GroupHuntRunSeed.FortressGateGroupWaitingAtFirstStation;
        var hunt = GroupHuntSeed.PublishedFortressGateForUpToFour;
        var atFirstStation = new LocationDto(hunt.Stations[0].Location!.Latitude, hunt.Stations[0].Location!.Longitude);

        var response = await client.PostAsJsonAsync($"/api/games/group-hunt-runs/{run.Id}/check-in",
            atFirstStation, JsonOptions);

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        var stored = ReadRun(run.Id);
        stored.ActiveStationNumber.Should().Be(2);
        stored.FoundStations.Select(found => found.Number).Should().Equal(1);
        stored.AssignedClues.Select(assigned => assigned.Clue).Should().BeEquivalentTo(hunt.Stations[1].Clues);
        stored.Arrivals.Should().BeEmpty();
    }

    [Fact]
    public async Task Arrival_in_a_run_that_does_not_exist_is_reported_as_missing()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");

        var response = await client.PostAsJsonAsync($"/api/games/group-hunt-runs/{Guid.NewGuid()}/check-in",
            AtFirstCityCenterStation, JsonOptions);

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task Arrival_that_completes_the_hunt_stores_the_successful_run_and_every_member_solves_it_with_its_xp()
    {
        var client = Factory.CreateClientFor(GroupHuntRunSeed.MemberWithoutExperience, "explorer");
        var run = GroupHuntRunSeed.DanubeParkGroupWaitingAtLastStation;
        var hunt = GroupHuntSeed.PublishedDanubeParkWithoutWaitingRoom;
        var totalBefore = ReadTotalXp(ExplorerExperienceSeed.ExplorerWithRecordedTotalXp)!.Value;

        var response = await client.PostAsJsonAsync($"/api/games/group-hunt-runs/{run.Id}/check-in",
            AtLastDanubeParkStation, JsonOptions);

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        ReadRun(run.Id).Status.Should().Be(GroupHuntRunStatus.Succeeded);
        using var context = Factory.CreateContext<GamesDbContext>();
        context.ChallengeProgresses.AsNoTracking()
            .Where(progress => progress.ChallengeId == hunt.Id)
            .Select(progress => new { progress.TouristId, Solved = progress.SolvedAt != null })
            .Should().BeEquivalentTo(new[]
            {
                new { TouristId = ExplorerExperienceSeed.ExplorerWithRecordedTotalXp, Solved = true },
                new { TouristId = GroupHuntRunSeed.MemberWithoutExperience, Solved = true }
            });
        ReadTotalXp(ExplorerExperienceSeed.ExplorerWithRecordedTotalXp).Should().Be(totalBefore + hunt.Xp);
        ReadTotalXp(GroupHuntRunSeed.MemberWithoutExperience).Should().Be(hunt.Xp);
    }

    [Fact]
    public async Task Anonymous_user_cannot_check_in()
    {
        var client = Factory.CreateClient();

        var response = await client.PostAsJsonAsync(
            $"/api/games/group-hunt-runs/{GroupHuntRunSeed.CityCenterGroupOfDemoExplorerAndExplorer.Id}/check-in",
            AtFirstCityCenterStation, JsonOptions);

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Administrator_cannot_check_in()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");

        var response = await client.PostAsJsonAsync(
            $"/api/games/group-hunt-runs/{GroupHuntRunSeed.CityCenterGroupOfDemoExplorerAndExplorer.Id}/check-in",
            AtFirstCityCenterStation, JsonOptions);

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task Arrival_that_completes_the_hunt_gives_coins_to_every_member_who_gets_xp_and_none_to_a_member_who_already_solved_it()
    {
        var client = Factory.CreateClientFor(GroupHuntRunSeed.MemberNotYetAtLastStation, "explorer");
        var run = GroupHuntRunSeed.FortressGateGroupWaitingAtLastStation;
        var hunt = GroupHuntSeed.PublishedFortressGateForUpToFour;
        var solvedEarlier = CoinAccountSeed.AccountOfExplorerWhoSolvedFortressGateHuntEarlier;
        var lastStation = hunt.Stations[2].Location!;

        var response = await client.PostAsJsonAsync($"/api/games/group-hunt-runs/{run.Id}/check-in",
            new LocationDto(lastStation.Latitude, lastStation.Longitude), JsonOptions);

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        ReadRun(run.Id).Status.Should().Be(GroupHuntRunStatus.Succeeded);
        var reason = new CoinReason(CoinReasonKind.Challenge, hunt.Name);
        ReadCoinChanges(GroupHuntRunSeed.MemberWaitingAtLastStation)
            .Select(change => (change.Amount, change.Reason)).Should().Equal((hunt.Xp, reason));
        ReadCoinChanges(GroupHuntRunSeed.MemberNotYetAtLastStation)
            .Select(change => (change.Amount, change.Reason)).Should().Equal((hunt.Xp, reason));
        ReadCoinChanges(solvedEarlier.TouristId)
            .Select(change => change.Id).Should().BeEquivalentTo(solvedEarlier.Changes.Select(change => change.Id));
    }
}

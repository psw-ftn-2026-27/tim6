using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using Games.Application.Challenges;
using Games.Application.ExplorerExperiences;
using Games.Application.GroupHuntPlaying;
using Games.Tests.Integration.Seeds;
using Shared.Tests;
using Xunit;

namespace Games.Tests.Integration.GroupHuntPlaying;

public class GroupHuntPlayingQueryTests : BaseIntegrationTest
{
    public GroupHuntPlayingQueryTests(GamesApiFactory factory) : base(factory) { }

    [Fact]
    public async Task Run_state_shows_the_member_the_content_of_only_their_own_clues_and_of_the_others_only_the_count_with_the_emails()
    {
        var client = Factory.CreateClientFor(GroupHuntRunSeed.IdentityDemoExplorer, "explorer");
        var run = GroupHuntRunSeed.CityCenterGroupOfDemoExplorerAndExplorer;

        var state = await client.GetFromJsonAsync<GroupHuntRunStateDto>(
            $"/api/games/group-hunt-runs/{run.Id}", JsonOptions);

        state!.MyClues.Should().Equal(run.AssignedClues
            .Where(assigned => assigned.TouristId == GroupHuntRunSeed.IdentityDemoExplorer)
            .Select(assigned => new ClueDto(assigned.Clue.Text, assigned.Clue.Photo)));
        state.Members.Should().Equal(
            new RunMemberDto(GroupHuntRunSeed.IdentityDemoExplorer, GroupHuntRunSeed.IdentityDemoExplorerEmail,
                run.AssignedClues.Count(assigned => assigned.TouristId == GroupHuntRunSeed.IdentityDemoExplorer), null),
            new RunMemberDto(WellKnownUsers.Explorer, "Explorer",
                run.AssignedClues.Count(assigned => assigned.TouristId == WellKnownUsers.Explorer), null));
    }

    [Fact]
    public async Task Run_state_shows_how_long_the_waiting_member_still_waits_and_the_stations_found_so_far()
    {
        var client = Factory.CreateClientFor(GroupHuntRunSeed.MemberWithoutExperience, "explorer");
        var run = GroupHuntRunSeed.DanubeParkGroupWaitingAtLastStation;
        var hunt = GroupHuntSeed.PublishedDanubeParkWithoutWaitingRoom;
        var waitingUntil = run.Arrivals.Single().ArrivedAt.AddMinutes(5);
        var mostSecondsLeft = (int)Math.Ceiling((waitingUntil - DateTime.UtcNow).TotalSeconds);

        var state = await client.GetFromJsonAsync<GroupHuntRunStateDto>(
            $"/api/games/group-hunt-runs/{run.Id}", JsonOptions);

        var fewestSecondsLeft = (int)Math.Ceiling((waitingUntil - DateTime.UtcNow).TotalSeconds);
        state!.Members.Single(member => member.Id == ExplorerExperienceSeed.ExplorerWithRecordedTotalXp)
            .WaitingSecondsLeft.Should().BeInRange(fewestSecondsLeft, mostSecondsLeft);
        state.Members.Single(member => member.Id == GroupHuntRunSeed.MemberWithoutExperience)
            .WaitingSecondsLeft.Should().BeNull();
        state.FoundStations.Select(found => (found.Number, found.Photo)).Should().Equal(
            run.FoundStations.Select(found => (found.Number, hunt.Stations[found.Number - 1].Photo)));
    }

    [Fact]
    public async Task Completed_run_shows_every_found_station_its_duration_and_the_xp_and_coins_the_group_gave_the_member()
    {
        var client = Factory.CreateClientFor(ExplorerExperienceSeed.ExplorerRewardedByCityCenterGroup, "explorer");
        var run = GroupHuntRunSeed.CityCenterGroupThatCompletedTheHunt;
        var award = ExplorerExperienceSeed.CityCenterGroupAward;

        var state = await client.GetFromJsonAsync<GroupHuntRunStateDto>(
            $"/api/games/group-hunt-runs/{run.Id}", JsonOptions);

        state!.FoundStations.Select(found => found.Number).Should().Equal(1, 2, 3);
        state.Duration.Should().Be(new TimeSpan(1, 2, 3, 0));
        state.XpAward.Should().Be(XpAwardDto.From(award.Amount, award.TotalBefore, award.TotalAfter, award.Coins));
    }

    [Fact]
    public async Task Completed_run_shows_no_xp_to_a_member_who_had_solved_the_hunt_with_another_group()
    {
        var client = Factory.CreateClientFor(ExplorerExperienceSeed.ExplorerWhoSolvedCityCenterEarlier, "explorer");
        var run = GroupHuntRunSeed.CityCenterGroupThatCompletedTheHunt;

        var state = await client.GetFromJsonAsync<GroupHuntRunStateDto>(
            $"/api/games/group-hunt-runs/{run.Id}", JsonOptions);

        state!.XpAward.Should().BeNull();
    }

    [Fact]
    public async Task Run_is_reported_as_missing_to_an_explorer_who_is_not_its_member()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.SecondExplorer, "explorer");

        var response = await client.GetAsync(
            $"/api/games/group-hunt-runs/{GroupHuntRunSeed.CityCenterGroupOfDemoExplorerAndExplorer.Id}");

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task Anonymous_user_cannot_open_a_run()
    {
        var client = Factory.CreateClient();

        var response = await client.GetAsync(
            $"/api/games/group-hunt-runs/{GroupHuntRunSeed.CityCenterGroupOfDemoExplorerAndExplorer.Id}");

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Administrator_cannot_open_a_run()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");

        var response = await client.GetAsync(
            $"/api/games/group-hunt-runs/{GroupHuntRunSeed.CityCenterGroupOfDemoExplorerAndExplorer.Id}");

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }
}

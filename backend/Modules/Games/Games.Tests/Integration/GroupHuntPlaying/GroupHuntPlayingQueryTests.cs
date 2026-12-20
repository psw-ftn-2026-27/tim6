using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using Games.Application.Challenges;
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

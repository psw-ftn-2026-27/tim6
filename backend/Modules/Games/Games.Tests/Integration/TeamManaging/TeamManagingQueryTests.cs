using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using Games.Application.TeamManaging;
using Games.Tests.Integration.Seeds;
using Shared.Tests;
using Xunit;

namespace Games.Tests.Integration.TeamManaging;

public class TeamManagingQueryTests : BaseIntegrationTest
{
    public TeamManagingQueryTests(GamesApiFactory factory) : base(factory) { }

    [Fact]
    public async Task My_teams_are_only_the_teams_the_explorer_is_a_member_of()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");

        var teams = await client.GetFromJsonAsync<List<TeamSummaryDto>>("/api/games/teams/mine", JsonOptions);

        teams!.Select(team => team.Id).Should().BeEquivalentTo(TeamSeed.All
            .Where(team => team.IsMember(WellKnownUsers.Explorer))
            .Select(team => team.Id));
    }

    [Fact]
    public async Task Member_sees_the_name_of_the_team_and_its_members_with_whether_they_follow_them()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");
        var team = TeamSeed.DemoExplorerAndExplorer;

        var shown = await client.GetFromJsonAsync<TeamDto>($"/api/games/teams/{team.Id}", JsonOptions);

        shown!.Name.Should().Be(team.Name.Value);
        shown.Members.Should().BeEquivalentTo(new[]
        {
            new TeamMemberDto(GroupHuntRunSeed.IdentityDemoExplorer, GroupHuntRunSeed.IdentityDemoExplorerEmail, false),
            new TeamMemberDto(WellKnownUsers.Explorer, "Explorer", false)
        });
    }

    [Fact]
    public async Task Team_is_reported_as_missing_to_an_explorer_who_is_not_its_member()
    {
        var client = Factory.CreateClientFor(GroupHuntRunSeed.LakeThirdMember, "explorer");

        var response = await client.GetAsync($"/api/games/teams/{TeamSeed.ExplorerAndSecondExplorer.Id}");

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task Anonymous_user_cannot_open_their_teams()
    {
        var client = Factory.CreateClient();

        var response = await client.GetAsync("/api/games/teams/mine");

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Administrator_cannot_open_teams()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");

        var response = await client.GetAsync("/api/games/teams/mine");

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }
}

using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using Games.Application.TeamManaging;
using Games.Infrastructure.Persistence;
using Games.Tests.Integration.Seeds;
using Shared.Tests;
using Xunit;

namespace Games.Tests.Integration.TeamManaging;

public class TeamManagingCommandTests : BaseIntegrationTest
{
    private static readonly Guid TeamOfTwoId = TeamSeed.ExplorerAndSecondExplorer.Id;

    public TeamManagingCommandTests(GamesApiFactory factory) : base(factory) { }

    private bool TeamExists(Guid teamId)
    {
        using var context = Factory.CreateContext<GamesDbContext>();
        return context.Teams.Any(team => team.Id == teamId);
    }

    [Fact]
    public async Task Member_leaving_a_team_of_two_deletes_the_team()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");

        var response = await client.PostAsync($"/api/games/teams/{TeamOfTwoId}/leave", null);

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        TeamExists(TeamOfTwoId).Should().BeFalse();
    }

    [Fact]
    public async Task Explorer_who_is_not_a_member_cannot_leave_the_team_and_it_stays()
    {
        var client = Factory.CreateClientFor(GroupHuntRunSeed.LakeThirdMember, "explorer");

        var response = await client.PostAsync($"/api/games/teams/{TeamOfTwoId}/leave", null);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        TeamExists(TeamOfTwoId).Should().BeTrue();
    }

    [Fact]
    public async Task Leaving_a_team_that_does_not_exist_is_reported_as_missing()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");

        var response = await client.PostAsync($"/api/games/teams/{Guid.NewGuid()}/leave", null);

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task Anonymous_user_cannot_leave_a_team()
    {
        var client = Factory.CreateClient();

        var response = await client.PostAsync($"/api/games/teams/{TeamOfTwoId}/leave", null);

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Administrator_cannot_leave_a_team()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");

        var response = await client.PostAsync($"/api/games/teams/{TeamOfTwoId}/leave", null);

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task Anonymous_user_cannot_rename_a_team()
    {
        var client = Factory.CreateClient();

        var response = await client.PutAsJsonAsync($"/api/games/teams/{TeamOfTwoId}/name",
            new RenameTeamDto("Naša ekipa"), JsonOptions);

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Administrator_cannot_rename_a_team()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");

        var response = await client.PutAsJsonAsync($"/api/games/teams/{TeamOfTwoId}/name",
            new RenameTeamDto("Naša ekipa"), JsonOptions);

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }
}

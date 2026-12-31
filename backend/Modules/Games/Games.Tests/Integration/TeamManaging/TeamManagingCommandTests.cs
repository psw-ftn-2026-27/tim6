using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using Games.Application.TeamInviting;
using Games.Application.TeamManaging;
using Games.Domain.TeamInvitations;
using Games.Infrastructure.Persistence;
using Games.Tests.Integration.Seeds;
using Microsoft.EntityFrameworkCore;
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
    public async Task Member_leaving_a_team_of_three_leaves_the_team_with_the_other_two()
    {
        var team = TeamSeed.ExplorerAndTwoLakeMembers;
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");

        var response = await client.PostAsync($"/api/games/teams/{team.Id}/leave", null);

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        using var context = Factory.CreateContext<GamesDbContext>();
        context.Teams.AsNoTracking().Single(stored => stored.Id == team.Id).Members.Select(member => member.TouristId)
            .Should().BeEquivalentTo([GroupHuntRunSeed.LakeMemberWhoAccepted, GroupHuntRunSeed.LakeThirdMember]);
    }

    [Fact]
    public async Task Member_leaving_a_team_with_an_active_invitation_can_no_longer_go_on_it()
    {
        var invitation = TeamInvitationSeed.ActiveInvitationWithoutAnswers;
        var client = Factory.CreateClientFor(TeamSeed.FreeInvitee, "explorer");

        var response = await client.PostAsync($"/api/games/teams/{TeamSeed.TeamWithActiveInvitation.Id}/leave", null);

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        using var context = Factory.CreateContext<GamesDbContext>();
        var stored = context.TeamInvitations.AsNoTracking().Single(stored => stored.Id == invitation.Id);
        stored.Responses.Should().ContainSingle(answer => answer.TouristId == TeamSeed.FreeInvitee && !answer.IsGoing);
        stored.Status.Should().Be(TeamInvitationStatus.Active);
    }

    [Fact]
    public async Task Member_leaving_a_team_of_two_ends_its_active_invitation_and_cancels_the_deadline()
    {
        var invitation = TeamInvitationSeed.ActiveInvitationOfTeamOfTwo;
        var client = Factory.CreateClientFor(TeamSeed.InviteeInTeamOfTwo, "explorer");

        var response = await client.PostAsync($"/api/games/teams/{TeamSeed.TeamOfTwoWithActiveInvitation.Id}/leave", null);

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        using var context = Factory.CreateContext<GamesDbContext>();
        context.TeamInvitations.Single(stored => stored.Id == invitation.Id).Status
            .Should().Be(TeamInvitationStatus.EndedWithoutDeparture);
        Factory.Jobs.Cancelled.Should().ContainSingle(job =>
            job.JobName == TeamInvitationJobs.Deadline && job.EntityId == invitation.Id);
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

    private string ReadTeamName(Guid teamId)
    {
        using var context = Factory.CreateContext<GamesDbContext>();
        return context.Teams.Single(team => team.Id == teamId).Name.Value;
    }

    [Fact]
    public async Task Member_renaming_the_team_stores_the_new_name()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.SecondExplorer, "explorer");

        var response = await client.PutAsJsonAsync($"/api/games/teams/{TeamOfTwoId}/name",
            new RenameTeamDto("Naša ekipa"), JsonOptions);

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        ReadTeamName(TeamOfTwoId).Should().Be("Naša ekipa");
    }

    [Fact]
    public async Task Explorer_who_is_not_a_member_cannot_rename_the_team_and_its_name_stays()
    {
        var client = Factory.CreateClientFor(GroupHuntRunSeed.LakeThirdMember, "explorer");

        var response = await client.PutAsJsonAsync($"/api/games/teams/{TeamOfTwoId}/name",
            new RenameTeamDto("Naša ekipa"), JsonOptions);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        ReadTeamName(TeamOfTwoId).Should().Be(TeamSeed.ExplorerAndSecondExplorer.Name.Value);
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

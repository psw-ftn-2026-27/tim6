using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using Games.Application.TeamInviting;
using Games.Domain.TeamInvitations;
using Games.Tests.Integration.Seeds;
using Shared.Tests;
using Xunit;

namespace Games.Tests.Integration.TeamInviting;

public class TeamInvitingQueryTests : BaseIntegrationTest
{
    private static readonly Guid ActiveTeamId = TeamSeed.TeamWithActiveInvitation.Id;

    public TeamInvitingQueryTests(GamesApiFactory factory) : base(factory) { }

    [Fact]
    public async Task Hunts_to_invite_to_leave_out_those_the_inviter_solved_those_not_published_and_those_larger_than_the_team()
    {
        var client = Factory.CreateClientFor(ExplorerExperienceSeed.ExplorerRewardedByCityCenterGroup, "explorer");

        var hunts = await client.GetFromJsonAsync<List<InvitableHuntDto>>(
            $"/api/games/teams/{TeamSeed.TeamOfCityCenterSolver.Id}/invitable-hunts", JsonOptions);

        var ids = hunts!.Select(hunt => hunt.Id).ToList();
        ids.Should().Contain(GroupHuntSeed.PublishedVineyardForUpToThree.Id);
        ids.Should().NotContain([
            GroupHuntSeed.PublishedCityCenter.Id, GroupHuntSeed.DraftWithoutStationsOldTown.Id, GroupHuntSeed.RetiredParks.Id,
            GroupHuntSeed.PublishedTowerForThreeToFour.Id]);
    }

    [Fact]
    public async Task Invitation_shows_the_answers_the_status_and_that_the_free_reader_is_invited()
    {
        var invitation = TeamInvitationSeed.ActiveInvitationWithoutAnswers;
        var client = Factory.CreateClientFor(TeamSeed.FreeInvitee, "explorer");

        var state = await client.GetFromJsonAsync<TeamInvitationStateDto>($"/api/games/teams/{ActiveTeamId}/invitation", JsonOptions);

        state!.ReasonNotFree.Should().BeNull();
        state.Invitation!.Id.Should().Be(invitation.Id);
        state.Invitation.Status.Should().Be(TeamInvitationStatus.Active);
        state.Invitation.IsInvited.Should().BeTrue();
        state.Invitation.HuntExists.Should().BeTrue();
        state.Invitation.Responses.Should().Equal(new InvitationResponseDto(TeamSeed.InviterOfActiveInvitation, true));
    }

    [Fact]
    public async Task Invitation_tells_a_reader_who_plays_a_hunt_why_they_cannot_go()
    {
        var client = Factory.CreateClientFor(GroupHuntRunSeed.InviteeWhoPlaysAHunt, "explorer");

        var state = await client.GetFromJsonAsync<TeamInvitationStateDto>($"/api/games/teams/{ActiveTeamId}/invitation", JsonOptions);

        state!.ReasonNotFree.Should().Be(NotFreeReason.PlayingHunt);
    }

    [Fact]
    public async Task Invitation_that_set_off_on_a_deleted_hunt_says_the_hunt_no_longer_exists_and_the_reader_is_free()
    {
        var team = TeamSeed.TeamThatSetOffOnDeletedHunt;
        var client = Factory.CreateClientFor(GroupHuntRunSeed.HarborInvitee, "explorer");

        var state = await client.GetFromJsonAsync<TeamInvitationStateDto>($"/api/games/teams/{team.Id}/invitation", JsonOptions);

        state!.ReasonNotFree.Should().BeNull();
        state.Invitation!.Id.Should().Be(TeamInvitationSeed.InvitationThatSetOffOnDeletedHunt.Id);
        state.Invitation.Status.Should().Be(TeamInvitationStatus.Departed);
        state.Invitation.HuntExists.Should().BeFalse();
    }

    [Fact]
    public async Task Invitation_is_reported_as_missing_to_an_explorer_who_is_not_a_member_of_the_team()
    {
        var client = Factory.CreateClientFor(TeamSeed.MemberWhoInvites, "explorer");

        var response = await client.GetAsync($"/api/games/teams/{ActiveTeamId}/invitation");

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task Anonymous_user_cannot_see_the_invitation()
    {
        var client = Factory.CreateClient();

        var response = await client.GetAsync($"/api/games/teams/{ActiveTeamId}/invitation");

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Administrator_cannot_see_the_invitation()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");

        var response = await client.GetAsync($"/api/games/teams/{ActiveTeamId}/invitation");

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }
}

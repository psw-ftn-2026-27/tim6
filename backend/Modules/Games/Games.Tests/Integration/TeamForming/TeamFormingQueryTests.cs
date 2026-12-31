using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using Games.Application.TeamForming;
using Games.Domain.TeamOffers;
using Games.Tests.Integration.Seeds;
using Shared.Tests;
using Xunit;

namespace Games.Tests.Integration.TeamForming;

public class TeamFormingQueryTests : BaseIntegrationTest
{
    private static readonly Guid LakeRunId = GroupHuntRunSeed.LakeGroupWithOpenTeamOffer.Id;

    public TeamFormingQueryTests(GamesApiFactory factory) : base(factory) { }

    [Fact]
    public async Task Offer_shows_who_accepted_that_the_member_can_still_accept_and_whether_they_follow_the_others()
    {
        var client = Factory.CreateClientFor(GroupHuntRunSeed.LakeMemberWhoHasNotAccepted, "explorer");

        var offer = await client.GetFromJsonAsync<TeamOfferDto>(
            $"/api/games/group-hunt-runs/{LakeRunId}/team-offer", JsonOptions);

        offer!.State.Should().Be(TeamOfferState.CanAccept);
        offer.SecondsLeft.Should().BePositive();
        offer.Members.Should().BeEquivalentTo(new[]
        {
            new TeamOfferMemberDto(GroupHuntRunSeed.LakeMemberWhoAccepted, "Explorer", false, true),
            new TeamOfferMemberDto(GroupHuntRunSeed.LakeMemberWhoHasNotAccepted, "Explorer", false, false),
            new TeamOfferMemberDto(GroupHuntRunSeed.LakeThirdMember, "Explorer", false, false)
        });
    }

    [Fact]
    public async Task Member_of_the_team_that_formed_gets_its_name_and_id()
    {
        var client = Factory.CreateClientFor(GroupHuntRunSeed.VineyardMemberInTeam, "explorer");
        var team = TeamOfferSeed.VineyardTeamThatOneMemberLeft;

        var offer = await client.GetFromJsonAsync<TeamOfferDto>(
            $"/api/games/group-hunt-runs/{GroupHuntRunSeed.VineyardGroupThatStayedATeam.Id}/team-offer", JsonOptions);

        offer!.State.Should().Be(TeamOfferState.TeamFormed);
        offer.TeamId.Should().Be(team.Id);
        offer.TeamName.Should().Be(team.Name.Value);
    }

    [Fact]
    public async Task Member_who_left_the_team_that_formed_gets_neither_its_name_nor_its_id()
    {
        var client = Factory.CreateClientFor(GroupHuntRunSeed.VineyardMemberWhoLeftTheTeam, "explorer");

        var offer = await client.GetFromJsonAsync<TeamOfferDto>(
            $"/api/games/group-hunt-runs/{GroupHuntRunSeed.VineyardGroupThatStayedATeam.Id}/team-offer", JsonOptions);

        offer!.State.Should().Be(TeamOfferState.NotInFormedTeam);
        offer.TeamId.Should().BeNull();
        offer.TeamName.Should().BeNull();
    }

    [Fact]
    public async Task Offer_is_reported_as_missing_to_an_explorer_who_did_not_play_the_hunt()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");

        var response = await client.GetAsync($"/api/games/group-hunt-runs/{LakeRunId}/team-offer");

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task Anonymous_user_cannot_open_an_offer()
    {
        var client = Factory.CreateClient();

        var response = await client.GetAsync($"/api/games/group-hunt-runs/{LakeRunId}/team-offer");

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Administrator_cannot_open_an_offer()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");

        var response = await client.GetAsync($"/api/games/group-hunt-runs/{LakeRunId}/team-offer");

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }
}

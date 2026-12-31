using System.Net;
using FluentAssertions;
using Games.Infrastructure.Persistence;
using Games.Tests.Integration.Seeds;
using Microsoft.EntityFrameworkCore;
using Shared.Tests;
using Xunit;

namespace Games.Tests.Integration.TeamForming;

public class TeamFormingCommandTests : BaseIntegrationTest
{
    private static readonly Guid LakeRunId = GroupHuntRunSeed.LakeGroupWithOpenTeamOffer.Id;

    public TeamFormingCommandTests(GamesApiFactory factory) : base(factory) { }

    private int CountTeams()
    {
        using var context = Factory.CreateContext<GamesDbContext>();
        return context.Teams.Count();
    }

    [Fact]
    public async Task Second_acceptance_stores_a_team_named_after_the_hunt_with_both_members_and_the_offer_remembers_it()
    {
        var client = Factory.CreateClientFor(GroupHuntRunSeed.LakeMemberWhoHasNotAccepted, "explorer");

        var response = await client.PostAsync($"/api/games/group-hunt-runs/{LakeRunId}/team-offer/accept", null);

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        using var context = Factory.CreateContext<GamesDbContext>();
        var offer = context.TeamOffers.AsNoTracking().Single(stored => stored.RunId == LakeRunId);
        var team = context.Teams.AsNoTracking().Single(stored => stored.Id == offer.TeamId);
        team.Name.Value.Should().Be("Team: " + GroupHuntSeed.PublishedLakeForUpToThree.Name);
        team.Members.Select(member => member.TouristId).Should().BeEquivalentTo(
            [GroupHuntRunSeed.LakeMemberWhoAccepted, GroupHuntRunSeed.LakeMemberWhoHasNotAccepted]);
    }

    [Fact]
    public async Task Third_member_who_accepts_after_the_team_formed_joins_it_and_no_other_team_forms()
    {
        var team = TeamOfferSeed.OrchardTeamOfFirstTwo;
        var teamsBefore = CountTeams();
        var client = Factory.CreateClientFor(GroupHuntRunSeed.OrchardThirdMember, "explorer");

        var response = await client.PostAsync(
            $"/api/games/group-hunt-runs/{GroupHuntRunSeed.OrchardGroupWithTeamOfFirstTwo.Id}/team-offer/accept", null);

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        CountTeams().Should().Be(teamsBefore);
        using var context = Factory.CreateContext<GamesDbContext>();
        context.Teams.AsNoTracking().Single(stored => stored.Id == team.Id).Members.Select(member => member.TouristId)
            .Should().BeEquivalentTo([
                GroupHuntRunSeed.OrchardFirstMember, GroupHuntRunSeed.OrchardSecondMember, GroupHuntRunSeed.OrchardThirdMember]);
    }

    [Fact]
    public async Task Explorer_who_did_not_play_the_hunt_is_rejected_and_no_team_forms()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.SecondExplorer, "explorer");
        var teamsBefore = CountTeams();

        var response = await client.PostAsync($"/api/games/group-hunt-runs/{LakeRunId}/team-offer/accept", null);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        CountTeams().Should().Be(teamsBefore);
    }

    [Fact]
    public async Task Acceptance_for_a_run_that_does_not_exist_is_reported_as_missing()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");
        var teamsBefore = CountTeams();

        var response = await client.PostAsync($"/api/games/group-hunt-runs/{Guid.NewGuid()}/team-offer/accept", null);

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        CountTeams().Should().Be(teamsBefore);
    }

    [Fact]
    public async Task Anonymous_user_cannot_accept()
    {
        var client = Factory.CreateClient();

        var response = await client.PostAsync($"/api/games/group-hunt-runs/{LakeRunId}/team-offer/accept", null);

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Administrator_cannot_accept()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");

        var response = await client.PostAsync($"/api/games/group-hunt-runs/{LakeRunId}/team-offer/accept", null);

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }
}

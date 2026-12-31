using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using Games.Application.TeamInviting;
using Games.Domain.GroupHuntRuns;
using Games.Domain.TeamInvitations;
using Games.Infrastructure.Persistence;
using Games.Tests.Integration.Seeds;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Shared.Contracts.Jobs;
using Shared.Tests;
using Xunit;

namespace Games.Tests.Integration.TeamInviting;

public class TeamInvitingCommandTests : BaseIntegrationTest
{
    private static readonly Guid VineyardId = GroupHuntSeed.PublishedVineyardForUpToThree.Id;

    public TeamInvitingCommandTests(GamesApiFactory factory) : base(factory) { }

    private TeamInvitation ReadInvitation(Guid invitationId)
    {
        using var context = Factory.CreateContext<GamesDbContext>();
        return context.TeamInvitations.AsNoTracking().Single(invitation => invitation.Id == invitationId);
    }

    private int CountInvitationsOf(Guid teamId)
    {
        using var context = Factory.CreateContext<GamesDbContext>();
        return context.TeamInvitations.Count(invitation => invitation.TeamId == teamId);
    }

    private int CountRunsOfVineyard()
    {
        using var context = Factory.CreateContext<GamesDbContext>();
        return context.GroupHuntRuns.Count(run => run.HuntId == VineyardId);
    }

    private GroupHuntRun? ReadRun(Guid? runId)
    {
        using var context = Factory.CreateContext<GamesDbContext>();
        return context.GroupHuntRuns.AsNoTracking().SingleOrDefault(run => run.Id == runId);
    }

    [Fact]
    public async Task Member_of_a_run_whose_hunt_was_deleted_is_free_and_invites_the_team_again()
    {
        var team = TeamSeed.TeamThatSetOffOnDeletedHunt;
        var client = Factory.CreateClientFor(GroupHuntRunSeed.HarborInviter, "explorer");

        var response = await client.PostAsJsonAsync($"/api/games/teams/{team.Id}/invitation", new InviteTeamDto(VineyardId));

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        using var context = Factory.CreateContext<GamesDbContext>();
        context.TeamInvitations.AsNoTracking()
            .Should().ContainSingle(invitation => invitation.TeamId == team.Id && invitation.Status == TeamInvitationStatus.Active)
            .Which.HuntId.Should().Be(VineyardId);
    }

    [Fact]
    public async Task Inviting_the_team_stores_an_active_invitation_where_the_inviter_goes_schedules_its_deadline_and_notifies_the_other_members()
    {
        var team = TeamSeed.TeamWithoutInvitation;
        var client = Factory.CreateClientFor(TeamSeed.MemberWhoInvites, "explorer");

        var response = await client.PostAsJsonAsync($"/api/games/teams/{team.Id}/invitation", new InviteTeamDto(VineyardId));

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        using var context = Factory.CreateContext<GamesDbContext>();
        var invitation = context.TeamInvitations.AsNoTracking().Single(stored => stored.TeamId == team.Id);
        invitation.Status.Should().Be(TeamInvitationStatus.Active);
        invitation.HuntId.Should().Be(VineyardId);
        invitation.AcceptorIds().Should().Equal(TeamSeed.MemberWhoInvites);
        Factory.Jobs.Scheduled.Should().ContainSingle(job =>
                job.JobName == TeamInvitationJobs.Deadline && job.EntityId == invitation.Id)
            .Which.ScheduledFor.Should().BeCloseTo(invitation.ExpiresAt, TimeSpan.FromMilliseconds(1));
        Factory.Notifications.Sent.Select(notification => notification.RecipientId).Should()
            .BeEquivalentTo([TeamSeed.SecondMemberWithoutInvitation, TeamSeed.ThirdMemberWithoutInvitation]);
        Factory.Notifications.Sent.Should().OnlyContain(notification =>
            notification.Type == TeamInvitingService.InvitedNotificationType && notification.EntityId == team.Id);
    }

    [Fact]
    public async Task Team_that_already_has_an_active_invitation_cannot_be_invited_again_and_nothing_new_is_stored()
    {
        var team = TeamSeed.TeamWithActiveInvitation;
        var before = CountInvitationsOf(team.Id);
        var client = Factory.CreateClientFor(TeamSeed.FreeInvitee, "explorer");

        var response = await client.PostAsJsonAsync($"/api/games/teams/{team.Id}/invitation", new InviteTeamDto(VineyardId));

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        CountInvitationsOf(team.Id).Should().Be(before);
        Factory.Jobs.Scheduled.Should().BeEmpty();
    }

    [Fact]
    public async Task Inviting_a_team_that_does_not_exist_is_reported_as_missing()
    {
        var client = Factory.CreateClientFor(TeamSeed.MemberWhoInvites, "explorer");

        var response = await client.PostAsJsonAsync($"/api/games/teams/{Guid.NewGuid()}/invitation", new InviteTeamDto(VineyardId));

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task Going_that_does_not_set_the_invitation_off_stores_the_answer_and_makes_no_run()
    {
        var invitation = TeamInvitationSeed.ActiveInvitationWithoutAnswers;
        var runsBefore = CountRunsOfVineyard();
        var client = Factory.CreateClientFor(TeamSeed.FreeInvitee, "explorer");

        var response = await client.PostAsync($"/api/games/teams/invitations/{invitation.Id}/accept", null);

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        var stored = ReadInvitation(invitation.Id);
        stored.HasAccepted(TeamSeed.FreeInvitee).Should().BeTrue();
        stored.Status.Should().Be(TeamInvitationStatus.Active);
        CountRunsOfVineyard().Should().Be(runsBefore);
    }

    [Fact]
    public async Task Going_that_fills_the_largest_group_makes_one_run_of_those_who_go_cancels_the_deadline_and_notifies_them()
    {
        var invitation = TeamInvitationSeed.InvitationOneAnswerFromSettingOff;
        var runsBefore = CountRunsOfVineyard();
        var client = Factory.CreateClientFor(TeamSeed.LastInviteeBeforeSettingOff, "explorer");

        var response = await client.PostAsync($"/api/games/teams/invitations/{invitation.Id}/accept", null);

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        var stored = ReadInvitation(invitation.Id);
        stored.Status.Should().Be(TeamInvitationStatus.Departed);
        CountRunsOfVineyard().Should().Be(runsBefore + 1);
        var run = ReadRun(stored.RunId);
        run!.Members.Should().Equal(
            TeamSeed.InviterOneAnswerFromSettingOff, TeamSeed.InviteeWhoAccepted, TeamSeed.LastInviteeBeforeSettingOff);
        Factory.Jobs.Cancelled.Should().ContainSingle(job =>
            job.JobName == TeamInvitationJobs.Deadline && job.EntityId == invitation.Id);
        Factory.Notifications.Sent.Select(notification => notification.RecipientId).Should().BeEquivalentTo(run.Members);
        Factory.Notifications.Sent.Should().OnlyContain(notification =>
            notification.Type == TeamDepartureRecorder.DepartedNotificationType && notification.EntityId == run.Id);
    }

    [Fact]
    public async Task Busy_member_cannot_go_and_the_answer_is_not_stored()
    {
        var invitation = TeamInvitationSeed.ActiveInvitationWithoutAnswers;
        var client = Factory.CreateClientFor(GroupHuntRunSeed.InviteeWhoPlaysAHunt, "explorer");

        var response = await client.PostAsync($"/api/games/teams/invitations/{invitation.Id}/accept", null);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        ReadInvitation(invitation.Id).Responses.Should().NotContain(answer => answer.TouristId == GroupHuntRunSeed.InviteeWhoPlaysAHunt);
    }

    [Fact]
    public async Task Answering_an_invitation_that_does_not_exist_is_reported_as_missing()
    {
        var client = Factory.CreateClientFor(TeamSeed.FreeInvitee, "explorer");

        var response = await client.PostAsync($"/api/games/teams/invitations/{Guid.NewGuid()}/accept", null);

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task Last_decline_that_leaves_too_few_who_go_ends_the_invitation_without_a_run_and_cancels_the_deadline()
    {
        var invitation = TeamInvitationSeed.InvitationOneDeclineFromEnding;
        var runsBefore = CountRunsOfVineyard();
        var client = Factory.CreateClientFor(TeamSeed.LastInviteeBeforeEnding, "explorer");

        var response = await client.PostAsync($"/api/games/teams/invitations/{invitation.Id}/decline", null);

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        var stored = ReadInvitation(invitation.Id);
        stored.Status.Should().Be(TeamInvitationStatus.EndedWithoutDeparture);
        stored.RunId.Should().BeNull();
        CountRunsOfVineyard().Should().Be(runsBefore);
        Factory.Jobs.Cancelled.Should().ContainSingle(job =>
            job.JobName == TeamInvitationJobs.Deadline && job.EntityId == invitation.Id);
    }

    [Fact]
    public async Task Expired_deadline_with_enough_who_go_sets_the_invitation_off_and_makes_their_run()
    {
        using var scope = Factory.Services.CreateScope();
        var handler = scope.ServiceProvider.GetServices<IJobHandler>()
            .Single(candidate => candidate.JobName == TeamInvitationJobs.Deadline);
        var invitation = TeamInvitationSeed.ExpiredInvitationWithEnoughAccepted;

        await handler.HandleAsync(invitation.Id, invitation.ExpiresAt);

        var stored = ReadInvitation(invitation.Id);
        stored.Status.Should().Be(TeamInvitationStatus.Departed);
        ReadRun(stored.RunId)!.Members.Should().Equal(
            TeamSeed.InviterOfExpiredInvitation, TeamSeed.InviteeWhoAcceptedBeforeTheDeadline);
    }

    [Fact]
    public async Task Anonymous_user_cannot_invite_a_team()
    {
        var client = Factory.CreateClient();

        var response = await client.PostAsJsonAsync(
            $"/api/games/teams/{TeamSeed.TeamWithoutInvitation.Id}/invitation", new InviteTeamDto(VineyardId));

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Administrator_cannot_invite_a_team()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");

        var response = await client.PostAsJsonAsync(
            $"/api/games/teams/{TeamSeed.TeamWithoutInvitation.Id}/invitation", new InviteTeamDto(VineyardId));

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task Anonymous_user_cannot_go()
    {
        var client = Factory.CreateClient();

        var response = await client.PostAsync(
            $"/api/games/teams/invitations/{TeamInvitationSeed.ActiveInvitationWithoutAnswers.Id}/accept", null);

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Administrator_cannot_go()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");

        var response = await client.PostAsync(
            $"/api/games/teams/invitations/{TeamInvitationSeed.ActiveInvitationWithoutAnswers.Id}/accept", null);

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task Anonymous_user_cannot_decline()
    {
        var client = Factory.CreateClient();

        var response = await client.PostAsync(
            $"/api/games/teams/invitations/{TeamInvitationSeed.ActiveInvitationWithoutAnswers.Id}/decline", null);

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Administrator_cannot_decline()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");

        var response = await client.PostAsync(
            $"/api/games/teams/invitations/{TeamInvitationSeed.ActiveInvitationWithoutAnswers.Id}/decline", null);

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }
}

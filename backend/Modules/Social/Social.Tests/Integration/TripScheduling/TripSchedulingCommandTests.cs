using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using Shared.Tests;
using Social.Application.TripScheduling;
using Social.Domain.TripSchedules;
using Social.Infrastructure.Persistence;
using Social.Tests.Integration.Seeds;
using Xunit;

namespace Social.Tests.Integration.TripScheduling;

public class TripSchedulingCommandTests : BaseIntegrationTest
{
    private static readonly Guid NoviSadTripId = TripSeed.SecondDemoExplorersNoviSadTripWithThirdDemoExplorerAsMember.Id;
    private static readonly Guid KarlovciTripId = TripSeed.SecondDemoExplorersKarlovciTripWithThirdDemoExplorerAsMember.Id;
    private static readonly Guid EndedTripId = TripSeed.SecondDemoExplorersEndedSofiaTripWithThirdDemoExplorersInvitation.Id;
    private static readonly Guid VineyardsProposalId = ActivityProposalSeed.VineyardsInKarlovciVotedForByBothMembers.Id;
    private static readonly TripSchedule KarlovciSchedule = TripScheduleSeed.KarlovciWithTwoActivitiesOnTheFirstDayAndOneOnTheSecond;

    public TripSchedulingCommandTests(SocialApiFactory factory) : base(factory) { }

    [Fact]
    public async Task Activity_scheduled_by_a_member_is_stored_in_the_schedule()
    {
        var client = Factory.CreateClientFor(FollowSeed.ThirdDemoExplorer, "explorer");
        var proposalId = ActivityProposalSeed.DanubeParkInNoviSadWithoutVotes.Id;
        var request = new ScheduleActivityDto(proposalId, new DateOnly(2031, 11, 8), new TimeOnly(16, 45));

        var response = await client.PostAsJsonAsync(ActivitiesUrl(NoviSadTripId), request);

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        StoredActivitiesOf(NoviSadTripId).Should().Equal(
            new ScheduledActivity(proposalId, new ActivityStart(new DateOnly(2031, 11, 8), new TimeOnly(16, 45))));
    }

    [Fact]
    public async Task Proposal_already_in_the_schedule_is_not_stored_again()
    {
        var client = Factory.CreateClientFor(FollowSeed.SecondDemoExplorer, "explorer");
        var request = new ScheduleActivityDto(VineyardsProposalId, new DateOnly(2031, 8, 23), new TimeOnly(12, 0));

        var response = await client.PostAsJsonAsync(ActivitiesUrl(KarlovciTripId), request);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        StoredActivitiesOf(KarlovciTripId).Should().BeEquivalentTo(KarlovciSchedule.Activities);
    }

    [Fact]
    public async Task Anonymous_user_cannot_schedule_an_activity()
    {
        var client = Factory.CreateClient();
        var request = new ScheduleActivityDto(VineyardsProposalId, new DateOnly(2031, 8, 23), new TimeOnly(12, 0));

        var response = await client.PostAsJsonAsync(ActivitiesUrl(KarlovciTripId), request);

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Administrator_cannot_schedule_an_activity()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");
        var request = new ScheduleActivityDto(VineyardsProposalId, new DateOnly(2031, 8, 23), new TimeOnly(12, 0));

        var response = await client.PostAsJsonAsync(ActivitiesUrl(KarlovciTripId), request);

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task Moved_activity_is_stored_with_the_new_day_and_start_time()
    {
        var client = Factory.CreateClientFor(FollowSeed.ThirdDemoExplorer, "explorer");
        var request = new MoveActivityDto(new DateOnly(2031, 8, 23), new TimeOnly(14, 15));
        var otherActivities = KarlovciSchedule.Activities.Where(activity => activity.ProposalId != VineyardsProposalId);

        var response = await client.PutAsJsonAsync(ActivityUrl(KarlovciTripId, VineyardsProposalId), request);

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        StoredActivitiesOf(KarlovciTripId).Should().BeEquivalentTo(
        [
            .. otherActivities,
            new ScheduledActivity(VineyardsProposalId, new ActivityStart(new DateOnly(2031, 8, 23), new TimeOnly(14, 15)))
        ]);
    }

    [Fact]
    public async Task Activity_cannot_be_moved_after_the_trip_has_ended_and_stays_in_place()
    {
        var client = Factory.CreateClientFor(FollowSeed.SecondDemoExplorer, "explorer");
        var proposalId = ActivityProposalSeed.VitoshaOnEndedSofiaTripVotedForBySecondDemoExplorer.Id;
        var request = new MoveActivityDto(new DateOnly(2026, 12, 6), new TimeOnly(12, 0));

        var response = await client.PutAsJsonAsync(ActivityUrl(EndedTripId, proposalId), request);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        StoredActivitiesOf(EndedTripId).Should().Equal(TripScheduleSeed.EndedSofiaWithVitosha.Activities);
    }

    [Fact]
    public async Task Anonymous_user_cannot_move_an_activity()
    {
        var client = Factory.CreateClient();
        var request = new MoveActivityDto(new DateOnly(2031, 8, 23), new TimeOnly(14, 15));

        var response = await client.PutAsJsonAsync(ActivityUrl(KarlovciTripId, VineyardsProposalId), request);

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Administrator_cannot_move_an_activity()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");
        var request = new MoveActivityDto(new DateOnly(2031, 8, 23), new TimeOnly(14, 15));

        var response = await client.PutAsJsonAsync(ActivityUrl(KarlovciTripId, VineyardsProposalId), request);

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task Removed_activity_disappears_from_the_schedule_and_its_proposal_and_votes_remain()
    {
        var client = Factory.CreateClientFor(FollowSeed.ThirdDemoExplorer, "explorer");
        var otherActivities = KarlovciSchedule.Activities.Where(activity => activity.ProposalId != VineyardsProposalId);

        var response = await client.DeleteAsync(ActivityUrl(KarlovciTripId, VineyardsProposalId));

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        StoredActivitiesOf(KarlovciTripId).Should().BeEquivalentTo(otherActivities);
        using var assertContext = Factory.CreateContext<SocialDbContext>();
        assertContext.ActivityProposals.Single(proposal => proposal.Id == VineyardsProposalId)
            .Votes.Should().BeEquivalentTo(ActivityProposalSeed.VineyardsInKarlovciVotedForByBothMembers.Votes);
    }

    [Fact]
    public async Task Activity_is_not_removed_by_a_user_who_is_not_a_member()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");

        var response = await client.DeleteAsync(ActivityUrl(KarlovciTripId, VineyardsProposalId));

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        StoredActivitiesOf(KarlovciTripId).Should().BeEquivalentTo(KarlovciSchedule.Activities);
    }

    [Fact]
    public async Task Anonymous_user_cannot_remove_an_activity()
    {
        var client = Factory.CreateClient();

        var response = await client.DeleteAsync(ActivityUrl(KarlovciTripId, VineyardsProposalId));

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Administrator_cannot_remove_an_activity()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");

        var response = await client.DeleteAsync(ActivityUrl(KarlovciTripId, VineyardsProposalId));

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    private static string ActivitiesUrl(Guid tripId) => $"/api/social/trips/{tripId}/schedule/activities";

    private static string ActivityUrl(Guid tripId, Guid proposalId) => $"{ActivitiesUrl(tripId)}/{proposalId}";

    private List<ScheduledActivity> StoredActivitiesOf(Guid tripId)
    {
        using var assertContext = Factory.CreateContext<SocialDbContext>();
        return assertContext.TripSchedules.Single(schedule => schedule.TripId == tripId).Activities.ToList();
    }
}

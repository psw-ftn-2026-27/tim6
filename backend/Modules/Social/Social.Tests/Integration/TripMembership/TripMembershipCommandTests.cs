using System.Net;
using FluentAssertions;
using Shared.Tests;
using Social.Domain.Trips;
using Social.Infrastructure.Persistence;
using Social.Tests.Integration.Seeds;
using Xunit;

namespace Social.Tests.Integration.TripMembership;

public class TripMembershipCommandTests : BaseIntegrationTest
{
    private static readonly Guid InvitingTripId = TripSeed.SecondDemoExplorersAthensTripWithThirdDemoExplorersInvitation.Id;
    private static readonly Guid EndedTripId = TripSeed.SecondDemoExplorersEndedSofiaTripWithThirdDemoExplorersInvitation.Id;
    private static readonly Guid SharedTripId = TripSeed.SecondDemoExplorersParisTripWithThirdDemoExplorerAsMember.Id;

    public TripMembershipCommandTests(SocialApiFactory factory) : base(factory) { }

    [Fact]
    public async Task Invited_user_who_accepts_becomes_a_member_and_the_invitation_disappears()
    {
        var client = Factory.CreateClientFor(FollowSeed.ThirdDemoExplorer, "explorer");

        var response = await client.PostAsync($"/api/social/trips/{InvitingTripId}/invitation/accept", null);

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        using var assertContext = Factory.CreateContext<SocialDbContext>();
        var stored = assertContext.Trips.Single(trip => trip.Id == InvitingTripId);
        stored.Members.Should().ContainSingle(member => member.UserId == FollowSeed.ThirdDemoExplorer);
        stored.Invitations.Should().NotContain(invitation => invitation.UserId == FollowSeed.ThirdDemoExplorer);
    }

    [Fact]
    public async Task Invitation_to_a_trip_that_has_ended_is_not_accepted_and_stays_unchanged()
    {
        var client = Factory.CreateClientFor(FollowSeed.ThirdDemoExplorer, "explorer");

        var response = await client.PostAsync($"/api/social/trips/{EndedTripId}/invitation/accept", null);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        using var assertContext = Factory.CreateContext<SocialDbContext>();
        var stored = assertContext.Trips.Single(trip => trip.Id == EndedTripId);
        stored.Invitations.Should().Equal(
            TripSeed.SecondDemoExplorersEndedSofiaTripWithThirdDemoExplorersInvitation.Invitations);
        stored.Members.Should().NotContain(member => member.UserId == FollowSeed.ThirdDemoExplorer);
    }

    [Fact]
    public async Task Invitation_to_a_trip_that_no_longer_exists_cannot_be_accepted()
    {
        var client = Factory.CreateClientFor(FollowSeed.ThirdDemoExplorer, "explorer");
        using var arrangeContext = Factory.CreateContext<SocialDbContext>();
        var memberCountBefore = arrangeContext.Set<TripMember>().Count();

        var response = await client.PostAsync($"/api/social/trips/{Guid.NewGuid()}/invitation/accept", null);

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        using var assertContext = Factory.CreateContext<SocialDbContext>();
        assertContext.Set<TripMember>().Count().Should().Be(memberCountBefore);
    }

    [Fact]
    public async Task Anonymous_user_cannot_accept_a_trip_invitation()
    {
        var client = Factory.CreateClient();

        var response = await client.PostAsync($"/api/social/trips/{InvitingTripId}/invitation/accept", null);

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Administrator_cannot_accept_a_trip_invitation()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");

        var response = await client.PostAsync($"/api/social/trips/{InvitingTripId}/invitation/accept", null);

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task Declined_invitation_disappears_and_the_user_is_not_a_member()
    {
        var client = Factory.CreateClientFor(FollowSeed.ThirdDemoExplorer, "explorer");

        var response = await client.PostAsync($"/api/social/trips/{InvitingTripId}/invitation/decline", null);

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        using var assertContext = Factory.CreateContext<SocialDbContext>();
        var stored = assertContext.Trips.Single(trip => trip.Id == InvitingTripId);
        stored.Invitations.Should().NotContain(invitation => invitation.UserId == FollowSeed.ThirdDemoExplorer);
        stored.Members.Should().NotContain(member => member.UserId == FollowSeed.ThirdDemoExplorer);
    }

    [Fact]
    public async Task Anonymous_user_cannot_decline_a_trip_invitation()
    {
        var client = Factory.CreateClient();

        var response = await client.PostAsync($"/api/social/trips/{InvitingTripId}/invitation/decline", null);

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Administrator_cannot_decline_a_trip_invitation()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");

        var response = await client.PostAsync($"/api/social/trips/{InvitingTripId}/invitation/decline", null);

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    // Access to a trip is granted only by membership, so the missing member row is the lost access.
    [Fact]
    public async Task Member_who_leaves_the_trip_no_longer_has_access_to_it()
    {
        var client = Factory.CreateClientFor(FollowSeed.ThirdDemoExplorer, "explorer");

        var response = await client.DeleteAsync($"/api/social/trips/{SharedTripId}/membership");

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        using var assertContext = Factory.CreateContext<SocialDbContext>();
        var stored = assertContext.Trips.Single(trip => trip.Id == SharedTripId);
        stored.Members.Should().ContainSingle().Which.UserId.Should().Be(FollowSeed.SecondDemoExplorer);
    }

    [Fact]
    public async Task Proposals_and_votes_of_a_member_who_leaves_the_trip_stay_stored()
    {
        var client = Factory.CreateClientFor(FollowSeed.ThirdDemoExplorer, "explorer");
        var tripId = TripSeed.SecondDemoExplorersNoviSadTripWithThirdDemoExplorerAsMember.Id;
        var seeded = ActivityProposalSeed.MonasteriesInNoviSadProposedAndVotedForByThirdDemoExplorer;

        var response = await client.DeleteAsync($"/api/social/trips/{tripId}/membership");

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        using var assertContext = Factory.CreateContext<SocialDbContext>();
        assertContext.Trips.Single(trip => trip.Id == tripId).Members
            .Should().NotContain(member => member.UserId == FollowSeed.ThirdDemoExplorer);
        var stored = assertContext.ActivityProposals.Single(proposal => proposal.Id == seeded.Id);
        stored.ProposerId.Should().Be(FollowSeed.ThirdDemoExplorer);
        stored.Votes.Should().ContainSingle().Which.UserId.Should().Be(FollowSeed.ThirdDemoExplorer);
    }

    [Fact]
    public async Task Creator_who_tries_to_leave_their_trip_stays_a_member()
    {
        var client = Factory.CreateClientFor(FollowSeed.SecondDemoExplorer, "explorer");

        var response = await client.DeleteAsync($"/api/social/trips/{SharedTripId}/membership");

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        using var assertContext = Factory.CreateContext<SocialDbContext>();
        var stored = assertContext.Trips.Single(trip => trip.Id == SharedTripId);
        stored.Members.Should().ContainSingle(member => member.UserId == FollowSeed.SecondDemoExplorer);
    }

    [Fact]
    public async Task Anonymous_user_cannot_leave_a_trip()
    {
        var client = Factory.CreateClient();

        var response = await client.DeleteAsync($"/api/social/trips/{SharedTripId}/membership");

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Administrator_cannot_leave_a_trip()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");

        var response = await client.DeleteAsync($"/api/social/trips/{SharedTripId}/membership");

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }
}

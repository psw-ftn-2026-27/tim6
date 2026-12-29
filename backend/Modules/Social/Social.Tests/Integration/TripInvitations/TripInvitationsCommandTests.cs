using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using Shared.Tests;
using Social.Application.TripInvitations;
using Social.Infrastructure.Persistence;
using Social.Tests.Integration.Seeds;
using Xunit;

namespace Social.Tests.Integration.TripInvitations;

public class TripInvitationsCommandTests : BaseIntegrationTest
{
    private static readonly Guid TripId = TripSeed.SecondDemoExplorersRomeTripWithoutInvitations.Id;
    private static readonly string InvitationsUrl = $"/api/social/trips/{TripId}/invitations";

    public TripInvitationsCommandTests(SocialApiFactory factory) : base(factory) { }

    [Fact]
    public async Task Invitation_of_a_friend_is_stored_and_the_friend_is_not_yet_a_member()
    {
        var client = Factory.CreateClientFor(FollowSeed.SecondDemoExplorer, "explorer");
        var request = new InviteFriendsDto([FollowSeed.ThirdDemoExplorer]);

        var response = await client.PostAsJsonAsync(InvitationsUrl, request);

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        using var assertContext = Factory.CreateContext<SocialDbContext>();
        var stored = assertContext.Trips.Single(trip => trip.Id == TripId);
        stored.Invitations.Should().ContainSingle(invitation => invitation.UserId == FollowSeed.ThirdDemoExplorer);
        stored.Members.Should().NotContain(member => member.UserId == FollowSeed.ThirdDemoExplorer);
    }

    [Fact]
    public async Task Invitation_of_a_user_the_creator_does_not_follow_back_is_not_stored()
    {
        var client = Factory.CreateClientFor(FollowSeed.SecondDemoExplorer, "explorer");
        var request = new InviteFriendsDto([FollowSeed.DemoExplorer]);

        var response = await client.PostAsJsonAsync(InvitationsUrl, request);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        using var assertContext = Factory.CreateContext<SocialDbContext>();
        var stored = assertContext.Trips.Single(trip => trip.Id == TripId);
        stored.Invitations.Should().NotContain(invitation => invitation.UserId == FollowSeed.DemoExplorer);
    }

    [Fact]
    public async Task Anonymous_user_cannot_invite_a_friend_to_a_trip()
    {
        var client = Factory.CreateClient();
        var request = new InviteFriendsDto([FollowSeed.ThirdDemoExplorer]);

        var response = await client.PostAsJsonAsync(InvitationsUrl, request);

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Administrator_cannot_invite_a_friend_to_a_trip()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");
        var request = new InviteFriendsDto([WellKnownUsers.SecondExplorer]);

        var response = await client.PostAsJsonAsync(InvitationsUrl, request);

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }
}

using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using Social.Application.TripInvitations;
using Social.Application.TripMembership;
using Social.Application.TripReading;
using Social.Infrastructure.Persistence;
using Social.Tests.Integration.Seeds;
using Xunit;

namespace Social.Tests.Integration.TripReading;

public class PredlozeniIntegracioniTestovi : BaseIntegrationTest
{
    public PredlozeniIntegracioniTestovi(SocialApiFactory factory) : base(factory) { }

    [Fact]
    public async Task My_trip_list_contains_created_and_joined_trips_in_order_of_their_start()
    {
        var client = Factory.CreateClientFor(FollowSeed.ThirdDemoExplorer, "explorer");
        var expected = TripSeed.All
            .Where(trip => trip.Members.Any(member => member.UserId == FollowSeed.ThirdDemoExplorer))
            .OrderBy(trip => trip.Period.StartDate)
            .Select(trip => (trip.Id, trip.OwnerId == FollowSeed.ThirdDemoExplorer));

        var trips = await client.GetFromJsonAsync<List<MyTripDto>>("/api/social/trips/mine", JsonOptions);

        trips!.Select(trip => (trip.Id, trip.IsCreator)).Should().Equal(expected);
    }

    [Fact]
    public async Task User_without_invitations_does_not_see_those_sent_to_others()
    {
        var client = Factory.CreateClientFor(FollowSeed.SecondDemoExplorer, "explorer");

        var invitations = await client.GetFromJsonAsync<List<ReceivedTripInvitationDto>>(
            "/api/social/trips/invitations", JsonOptions);

        invitations.Should().BeEmpty();
    }

    [Fact]
    public async Task User_other_than_the_creator_cannot_invite_the_creators_friend()
    {
        var client = Factory.CreateClientFor(FollowSeed.DemoExplorer, "explorer");
        var tripId = TripSeed.SecondDemoExplorersRomeTripWithoutInvitations.Id;

        var response = await client.PostAsJsonAsync($"/api/social/trips/{tripId}/invitations", new InviteFriendsDto([FollowSeed.ThirdDemoExplorer]));

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        using var assertContext = Factory.CreateContext<SocialDbContext>();
        assertContext.Trips.Single(trip => trip.Id == tripId).Invitations.Should().BeEmpty();
    }
}

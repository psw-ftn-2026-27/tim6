using System.Net.Http.Json;
using FluentAssertions;
using Social.Application.TripMembership;
using Social.Application.Trips;
using Social.Tests.Integration.Seeds;
using Xunit;

namespace Social.Tests.Integration.TripMembership;

public class TripMembershipQueryTests : BaseIntegrationTest
{
    public TripMembershipQueryTests(SocialApiFactory factory) : base(factory) { }

    [Fact]
    public async Task Invited_user_sees_the_invitation_with_the_data_and_the_creator_of_the_trip()
    {
        var client = Factory.CreateClientFor(FollowSeed.ThirdDemoExplorer, "explorer");
        var trip = TripSeed.SecondDemoExplorersAthensTripWithThirdDemoExplorersInvitation;
        var destination = new DestinationDto(
            trip.Destination.Name, trip.Destination.Latitude, trip.Destination.Longitude);

        var invitations = await client.GetFromJsonAsync<List<ReceivedTripInvitationDto>>(
            "/api/social/trips/invitations", JsonOptions);

        invitations.Should().ContainEquivalentOf(new ReceivedTripInvitationDto(
            trip.Id, FollowSeed.SecondDemoExplorer, FollowSeed.SecondDemoExplorerEmail, trip.Name, destination,
            trip.Period.StartDate, trip.Period.EndDate));
    }
}

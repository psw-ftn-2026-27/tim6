using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using Social.Application.TripInvitations;
using Social.Tests.Integration.Seeds;
using Xunit;

namespace Social.Tests.Integration.TripInvitations;

public class TripInvitationsQueryTests : BaseIntegrationTest
{
    public TripInvitationsQueryTests(SocialApiFactory factory) : base(factory) { }

    [Fact]
    public async Task Creator_sees_the_pending_invitations_with_the_invitees_email_and_sending_time()
    {
        var client = Factory.CreateClientFor(FollowSeed.SecondDemoExplorer, "explorer");
        var trip = TripSeed.SecondDemoExplorersAthensTripWithThirdDemoExplorersInvitation;

        var invitations = await client.GetFromJsonAsync<List<TripInvitationDto>>(
            $"/api/social/trips/{trip.Id}/invitations", JsonOptions);

        var seededInvitation = trip.Invitations.Single();
        invitations.Should().BeEquivalentTo(
            [new TripInvitationDto(seededInvitation.UserId, FollowSeed.ThirdDemoExplorerEmail, seededInvitation.SentAt)]);
    }

    [Fact]
    public async Task Member_other_than_the_creator_does_not_see_the_pending_invitations()
    {
        var client = Factory.CreateClientFor(FollowSeed.ThirdDemoExplorer, "explorer");
        var trip = TripSeed.SecondDemoExplorersParisTripWithThirdDemoExplorerAsMember;

        var response = await client.GetAsync($"/api/social/trips/{trip.Id}/invitations");

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }
}

using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using Shared.Tests;
using Social.Application.ActivityPlanning;
using Social.Domain.ActivityProposals;
using Social.Infrastructure.Persistence;
using Social.Tests.Integration.Seeds;
using Xunit;

namespace Social.Tests.Integration.ActivityPlanning;

public class ActivityPlanningCommandTests : BaseIntegrationTest
{
    private static readonly Guid NoviSadTripId = TripSeed.SecondDemoExplorersNoviSadTripWithThirdDemoExplorerAsMember.Id;
    private static readonly Guid EndedTripId = TripSeed.SecondDemoExplorersEndedSofiaTripWithThirdDemoExplorersInvitation.Id;
    private static readonly Guid MonasteriesProposalId = ActivityProposalSeed.MonasteriesInNoviSadProposedAndVotedForByThirdDemoExplorer.Id;
    private static readonly Guid StrandProposalId = ActivityProposalSeed.StrandInNoviSadVotedForByBothMembers.Id;
    private static readonly Guid EndedTripProposalId = ActivityProposalSeed.VitoshaOnEndedSofiaTripVotedForBySecondDemoExplorer.Id;

    public ActivityPlanningCommandTests(SocialApiFactory factory) : base(factory) { }

    [Fact]
    public async Task Tour_proposed_by_a_member_is_stored()
    {
        var client = Factory.CreateClientFor(FollowSeed.SecondDemoExplorer, "explorer");
        var request = new ProposeTourDto(TourSeed.PublishedVineyards.Id);

        var response = await client.PostAsJsonAsync($"/api/social/trips/{NoviSadTripId}/proposals/tour", request);

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var proposalId = await response.Content.ReadFromJsonAsync<Guid>(JsonOptions);
        using var assertContext = Factory.CreateContext<SocialDbContext>();
        var stored = assertContext.ActivityProposals.Single(proposal => proposal.Id == proposalId);
        stored.TripId.Should().Be(NoviSadTripId);
        stored.ProposerId.Should().Be(FollowSeed.SecondDemoExplorer);
        stored.TourId.Should().Be(TourSeed.PublishedVineyards.Id);
        stored.Location.Should().BeNull();
        stored.Votes.Should().BeEmpty();
    }

    [Fact]
    public async Task Tour_that_is_not_available_at_the_destination_is_not_stored_as_a_proposal()
    {
        var client = Factory.CreateClientFor(FollowSeed.SecondDemoExplorer, "explorer");
        var request = new ProposeTourDto(TourSeed.PublishedPalic.Id);

        var response = await client.PostAsJsonAsync($"/api/social/trips/{NoviSadTripId}/proposals/tour", request);

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        using var assertContext = Factory.CreateContext<SocialDbContext>();
        assertContext.ActivityProposals.Any(proposal => proposal.TourId == TourSeed.PublishedPalic.Id).Should().BeFalse();
    }

    [Fact]
    public async Task Tour_is_not_stored_as_a_proposal_when_only_the_exact_destination_is_close_enough_to_its_start()
    {
        var client = Factory.CreateClientFor(FollowSeed.SecondDemoExplorer, "explorer");
        var tourId = TourSeed.PublishedRumaNearTheEdgeOfTheNoviSadArea.Id;
        var request = new ProposeTourDto(tourId);

        var response = await client.PostAsJsonAsync($"/api/social/trips/{NoviSadTripId}/proposals/tour", request);

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        using var assertContext = Factory.CreateContext<SocialDbContext>();
        assertContext.ActivityProposals.Any(proposal => proposal.TourId == tourId).Should().BeFalse();
    }

    [Fact]
    public async Task User_who_is_not_a_member_is_refused_before_the_tour_is_looked_up()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");
        var request = new ProposeTourDto(TourSeed.PublishedPalic.Id);

        var response = await client.PostAsJsonAsync($"/api/social/trips/{NoviSadTripId}/proposals/tour", request);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        using var assertContext = Factory.CreateContext<SocialDbContext>();
        assertContext.ActivityProposals.Any(proposal => proposal.TourId == TourSeed.PublishedPalic.Id).Should().BeFalse();
    }

    [Fact]
    public async Task Tour_already_proposed_for_the_trip_is_not_stored_again()
    {
        var client = Factory.CreateClientFor(FollowSeed.SecondDemoExplorer, "explorer");
        var request = new ProposeTourDto(TourSeed.PublishedMonasteries.Id);

        var response = await client.PostAsJsonAsync($"/api/social/trips/{NoviSadTripId}/proposals/tour", request);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        using var assertContext = Factory.CreateContext<SocialDbContext>();
        assertContext.ActivityProposals
            .Where(proposal => proposal.TripId == NoviSadTripId && proposal.TourId == TourSeed.PublishedMonasteries.Id)
            .Select(proposal => proposal.Id)
            .Should().Equal(MonasteriesProposalId);
    }

    [Fact]
    public async Task Anonymous_user_cannot_propose_a_tour()
    {
        var client = Factory.CreateClient();
        var request = new ProposeTourDto(TourSeed.PublishedVineyards.Id);

        var response = await client.PostAsJsonAsync($"/api/social/trips/{NoviSadTripId}/proposals/tour", request);

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Administrator_cannot_propose_a_tour()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");
        var request = new ProposeTourDto(TourSeed.PublishedVineyards.Id);

        var response = await client.PostAsJsonAsync($"/api/social/trips/{NoviSadTripId}/proposals/tour", request);

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task Location_proposed_by_a_member_is_stored()
    {
        var client = Factory.CreateClientFor(FollowSeed.ThirdDemoExplorer, "explorer");
        var request = new ProposeLocationDto("Petrovaradinska tvrđava", 45.2523, 19.8617);

        var response = await client.PostAsJsonAsync($"/api/social/trips/{NoviSadTripId}/proposals/location", request);

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var proposalId = await response.Content.ReadFromJsonAsync<Guid>(JsonOptions);
        using var assertContext = Factory.CreateContext<SocialDbContext>();
        var stored = assertContext.ActivityProposals.Single(proposal => proposal.Id == proposalId);
        stored.TripId.Should().Be(NoviSadTripId);
        stored.ProposerId.Should().Be(FollowSeed.ThirdDemoExplorer);
        stored.TourId.Should().BeNull();
        stored.Location.Should().Be(new ProposedLocation("Petrovaradinska tvrđava", 45.2523, 19.8617));
        stored.Votes.Should().BeEmpty();
    }

    [Fact]
    public async Task Location_proposed_without_a_point_is_stored()
    {
        var client = Factory.CreateClientFor(FollowSeed.ThirdDemoExplorer, "explorer");
        var request = new ProposeLocationDto("Petrovaradinska tvrđava", null, null);

        var response = await client.PostAsJsonAsync($"/api/social/trips/{NoviSadTripId}/proposals/location", request);

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var proposalId = await response.Content.ReadFromJsonAsync<Guid>(JsonOptions);
        using var assertContext = Factory.CreateContext<SocialDbContext>();
        var stored = assertContext.ActivityProposals.Single(proposal => proposal.Id == proposalId);
        stored.Location.Should().Be(new ProposedLocation("Petrovaradinska tvrđava", null, null));
    }

    [Fact]
    public async Task Location_is_not_stored_as_a_proposal_for_a_trip_that_has_ended()
    {
        var client = Factory.CreateClientFor(FollowSeed.SecondDemoExplorer, "explorer");
        var request = new ProposeLocationDto("Bojana", 42.6447, 23.2662);
        using var arrangeContext = Factory.CreateContext<SocialDbContext>();
        var proposalCountBefore = arrangeContext.ActivityProposals.Count();

        var response = await client.PostAsJsonAsync($"/api/social/trips/{EndedTripId}/proposals/location", request);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        using var assertContext = Factory.CreateContext<SocialDbContext>();
        assertContext.ActivityProposals.Count().Should().Be(proposalCountBefore);
    }

    [Fact]
    public async Task Anonymous_user_cannot_propose_a_location()
    {
        var client = Factory.CreateClient();
        var request = new ProposeLocationDto("Petrovaradinska tvrđava", 45.2523, 19.8617);

        var response = await client.PostAsJsonAsync($"/api/social/trips/{NoviSadTripId}/proposals/location", request);

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Administrator_cannot_propose_a_location()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");
        var request = new ProposeLocationDto("Petrovaradinska tvrđava", 45.2523, 19.8617);

        var response = await client.PostAsJsonAsync($"/api/social/trips/{NoviSadTripId}/proposals/location", request);

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task Vote_of_a_member_is_stored_next_to_the_votes_of_others()
    {
        var client = Factory.CreateClientFor(FollowSeed.SecondDemoExplorer, "explorer");

        var response = await client.PostAsync(VoteUrl(NoviSadTripId, MonasteriesProposalId), null);

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        VoterIdsOf(MonasteriesProposalId).Should().BeEquivalentTo([FollowSeed.ThirdDemoExplorer, FollowSeed.SecondDemoExplorer]);
    }

    [Fact]
    public async Task Vote_of_a_user_who_is_not_a_member_is_not_stored()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");

        var response = await client.PostAsync(VoteUrl(NoviSadTripId, MonasteriesProposalId), null);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        VoterIdsOf(MonasteriesProposalId).Should().Equal(FollowSeed.ThirdDemoExplorer);
    }

    [Fact]
    public async Task Anonymous_user_cannot_vote()
    {
        var client = Factory.CreateClient();

        var response = await client.PostAsync(VoteUrl(NoviSadTripId, MonasteriesProposalId), null);

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Administrator_cannot_vote()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");

        var response = await client.PostAsync(VoteUrl(NoviSadTripId, MonasteriesProposalId), null);

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task Withdrawing_a_vote_removes_only_the_members_own_vote()
    {
        var client = Factory.CreateClientFor(FollowSeed.SecondDemoExplorer, "explorer");

        var response = await client.DeleteAsync(VoteUrl(NoviSadTripId, StrandProposalId));

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        VoterIdsOf(StrandProposalId).Should().Equal(FollowSeed.ThirdDemoExplorer);
    }

    [Fact]
    public async Task Vote_cannot_be_withdrawn_after_the_trip_has_ended_and_stays_stored()
    {
        var client = Factory.CreateClientFor(FollowSeed.SecondDemoExplorer, "explorer");

        var response = await client.DeleteAsync(VoteUrl(EndedTripId, EndedTripProposalId));

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        VoterIdsOf(EndedTripProposalId).Should().Equal(FollowSeed.SecondDemoExplorer);
    }

    [Fact]
    public async Task Anonymous_user_cannot_withdraw_a_vote()
    {
        var client = Factory.CreateClient();

        var response = await client.DeleteAsync(VoteUrl(NoviSadTripId, StrandProposalId));

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Administrator_cannot_withdraw_a_vote()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");

        var response = await client.DeleteAsync(VoteUrl(NoviSadTripId, StrandProposalId));

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    private static string VoteUrl(Guid tripId, Guid proposalId) =>
        $"/api/social/trips/{tripId}/proposals/{proposalId}/vote";

    private List<Guid> VoterIdsOf(Guid proposalId)
    {
        using var assertContext = Factory.CreateContext<SocialDbContext>();
        return assertContext.ActivityProposals.Single(proposal => proposal.Id == proposalId)
            .Votes.Select(vote => vote.UserId).ToList();
    }
}

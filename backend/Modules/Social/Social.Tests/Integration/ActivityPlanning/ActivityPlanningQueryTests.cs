using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using Shared.Tests;
using Social.Application.ActivityPlanning;
using Social.Tests.Integration.Seeds;
using Xunit;

namespace Social.Tests.Integration.ActivityPlanning;

public class ActivityPlanningQueryTests : BaseIntegrationTest
{
    private static readonly Guid NoviSadTripId = TripSeed.SecondDemoExplorersNoviSadTripWithThirdDemoExplorerAsMember.Id;

    public ActivityPlanningQueryTests(SocialApiFactory factory) : base(factory) { }

    [Fact]
    public async Task Member_gets_the_proposals_with_the_most_votes_first_and_their_own_votes_marked()
    {
        var client = Factory.CreateClientFor(FollowSeed.SecondDemoExplorer, "explorer");
        var strand = ActivityProposalSeed.StrandInNoviSadVotedForByBothMembers;
        var monasteries = ActivityProposalSeed.MonasteriesInNoviSadProposedAndVotedForByThirdDemoExplorer;
        var danubePark = ActivityProposalSeed.DanubeParkInNoviSadWithoutVotes;
        var tour = TourSeed.PublishedMonasteries;

        var proposals = await client.GetFromJsonAsync<List<ActivityProposalDto>>(
            $"/api/social/trips/{NoviSadTripId}/proposals", JsonOptions);

        proposals.Should().Equal(
            new ActivityProposalDto(
                strand.Id, FollowSeed.ThirdDemoExplorer, FollowSeed.ThirdDemoExplorerEmail, null,
                new ProposedLocationDto(strand.Location!.Name, strand.Location.Latitude, strand.Location.Longitude), 2, true),
            new ActivityProposalDto(
                monasteries.Id, FollowSeed.ThirdDemoExplorer, FollowSeed.ThirdDemoExplorerEmail,
                new ProposedTourDto(tour.Id, tour.Name, tour.Difficulty.ToString(), tour.Length.Kilometers), null, 1, false),
            new ActivityProposalDto(
                danubePark.Id, FollowSeed.SecondDemoExplorer, FollowSeed.SecondDemoExplorerEmail, null,
                new ProposedLocationDto(danubePark.Location!.Name, danubePark.Location.Latitude, danubePark.Location.Longitude), 0, false));
    }

    [Fact]
    public async Task Votes_of_former_members_are_not_counted_and_do_not_move_a_proposal_up()
    {
        var client = Factory.CreateClientFor(FollowSeed.SecondDemoExplorer, "explorer");
        var tripId = TripSeed.SecondDemoExplorersLjubljanaTripThatTwoMembersLeft.Id;

        var proposals = await client.GetFromJsonAsync<List<ActivityProposalDto>>(
            $"/api/social/trips/{tripId}/proposals", JsonOptions);

        proposals!.Select(proposal => (proposal.Id, proposal.VoteCount)).Should().Equal(
            (ActivityProposalSeed.MarketInLjubljanaVotedForByTheOnlyMember.Id, 1),
            (ActivityProposalSeed.CastleInLjubljanaVotedForByTwoFormerMembers.Id, 0));
    }

    [Fact]
    public async Task Proposed_location_without_a_point_arrives_without_coordinates()
    {
        var client = Factory.CreateClientFor(FollowSeed.ThirdDemoExplorer, "explorer");
        var bakery = ActivityProposalSeed.BakeryInParisWithoutAPoint;

        var proposals = await client.GetFromJsonAsync<List<ActivityProposalDto>>(
            $"/api/social/trips/{bakery.TripId}/proposals", JsonOptions);

        proposals.Should().ContainSingle(proposal => proposal.Id == bakery.Id)
            .Which.Location.Should().Be(new ProposedLocationDto(bakery.Location!.Name, null, null));
    }

    [Fact]
    public async Task Available_tours_leave_out_distant_and_unpublished_ones_and_mark_those_already_proposed()
    {
        var client = Factory.CreateClientFor(FollowSeed.SecondDemoExplorer, "explorer");

        var tours = await client.GetFromJsonAsync<List<AvailableTourDto>>(
            $"/api/social/trips/{NoviSadTripId}/available-tours", JsonOptions);

        var tourIds = tours!.Select(tour => tour.TourId).ToList();
        tourIds.Should().NotContain(TourSeed.PublishedPalic.Id);
        tourIds.Should().NotContain(TourSeed.ArchivedFortressWalk.Id);
        tours.Should().ContainSingle(tour => tour.TourId == TourSeed.PublishedMonasteries.Id)
            .Which.IsProposed.Should().BeTrue();
        tours.Should().ContainSingle(tour => tour.TourId == TourSeed.PublishedVineyards.Id)
            .Which.IsProposed.Should().BeFalse();
    }

    [Fact]
    public async Task Tour_is_not_available_when_only_the_exact_destination_is_close_enough_to_its_start()
    {
        var client = Factory.CreateClientFor(FollowSeed.SecondDemoExplorer, "explorer");

        var tours = await client.GetFromJsonAsync<List<AvailableTourDto>>(
            $"/api/social/trips/{NoviSadTripId}/available-tours", JsonOptions);

        tours!.Select(tour => tour.TourId).Should().NotContain(TourSeed.PublishedRumaNearTheEdgeOfTheNoviSadArea.Id);
    }

    [Fact]
    public async Task User_who_is_not_a_member_does_not_get_the_proposals()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");

        var response = await client.GetAsync($"/api/social/trips/{NoviSadTripId}/proposals");

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }
}

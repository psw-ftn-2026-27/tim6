using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using Shared.Tests;
using Social.Application.TripScheduling;
using Social.Tests.Integration.Seeds;
using Xunit;

namespace Social.Tests.Integration.TripScheduling;

public class TripSchedulingQueryTests : BaseIntegrationTest
{
    public TripSchedulingQueryTests(SocialApiFactory factory) : base(factory) { }

    [Fact]
    public async Task Member_gets_activities_by_day_and_start_time_and_unscheduled_proposals_with_the_most_votes_first()
    {
        var client = Factory.CreateClientFor(FollowSeed.ThirdDemoExplorer, "explorer");
        var trip = TripSeed.SecondDemoExplorersKarlovciTripWithThirdDemoExplorerAsMember;
        var chapel = ActivityProposalSeed.ChapelInKarlovciVotedForByBothMembers;
        var tasting = ActivityProposalSeed.BermetTastingInKarlovciWithoutAPoint;
        var vineyards = ActivityProposalSeed.VineyardsInKarlovciVotedForByBothMembers;
        var fountain = ActivityProposalSeed.FountainInKarlovciVotedForByThirdDemoExplorer;
        var gymnasium = ActivityProposalSeed.GymnasiumInKarlovciWithoutVotes;
        var tour = TourSeed.PublishedVineyards;
        var tourStart = tour.KeyPoints[0].Location;

        var schedule = await client.GetFromJsonAsync<TripScheduleDto>(ScheduleUrl(trip.Id), JsonOptions);

        schedule!.StartDate.Should().Be(trip.Period.StartDate);
        schedule.EndDate.Should().Be(trip.Period.EndDate);
        schedule.Destination.Should().BeEquivalentTo(trip.Destination);
        schedule.ScheduledActivities.Should().Equal(
            new ScheduledActivityDto(
                chapel.Id, new DateOnly(2031, 8, 20), new TimeOnly(10, 0),
                chapel.Location!.Name, chapel.Location.Latitude, chapel.Location.Longitude),
            new ScheduledActivityDto(
                tasting.Id, new DateOnly(2031, 8, 20), new TimeOnly(18, 30), tasting.Location!.Name, null, null),
            new ScheduledActivityDto(
                vineyards.Id, new DateOnly(2031, 8, 21), new TimeOnly(9, 0),
                tour.Name, tourStart.Latitude, tourStart.Longitude));
        schedule.UnscheduledProposals.Should().Equal(
            new UnscheduledProposalDto(
                fountain.Id, fountain.Location!.Name, fountain.Location.Latitude, fountain.Location.Longitude, 1),
            new UnscheduledProposalDto(
                gymnasium.Id, gymnasium.Location!.Name, gymnasium.Location.Latitude, gymnasium.Location.Longitude, 0));
    }

    [Fact]
    public async Task Votes_of_former_members_are_not_counted_and_do_not_move_an_unscheduled_proposal_up()
    {
        var client = Factory.CreateClientFor(FollowSeed.SecondDemoExplorer, "explorer");
        var tripId = TripSeed.SecondDemoExplorersLjubljanaTripThatTwoMembersLeft.Id;

        var schedule = await client.GetFromJsonAsync<TripScheduleDto>(ScheduleUrl(tripId), JsonOptions);

        schedule!.UnscheduledProposals.Select(proposal => (proposal.ProposalId, proposal.VoteCount)).Should().Equal(
            (ActivityProposalSeed.MarketInLjubljanaVotedForByTheOnlyMember.Id, 1),
            (ActivityProposalSeed.CastleInLjubljanaVotedForByTwoFormerMembers.Id, 0));
    }

    [Fact]
    public async Task User_who_is_not_a_member_does_not_get_the_schedule()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");
        var tripId = TripSeed.SecondDemoExplorersKarlovciTripWithThirdDemoExplorerAsMember.Id;

        var response = await client.GetAsync(ScheduleUrl(tripId));

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    private static string ScheduleUrl(Guid tripId) => $"/api/social/trips/{tripId}/schedule";
}

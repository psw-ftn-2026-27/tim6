using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using Shared.Tests;
using Social.Application.TripAuthoring;
using Social.Application.Trips;
using Social.Domain.Trips;
using Social.Infrastructure.Persistence;
using Social.Tests.Integration.Seeds;
using Xunit;

namespace Social.Tests.Integration.TripAuthoring;

public class TripAuthoringCommandTests : BaseIntegrationTest
{
    public TripAuthoringCommandTests(SocialApiFactory factory) : base(factory) { }

    private static CreateTripDto LisbonTrip(DateOnly startDate, DateOnly endDate) =>
        new("Lisabon sa društvom", new DestinationDto("Lisabon", 38.7223, -9.1393), startDate, endDate);

    [Fact]
    public async Task Explorer_creates_a_trip_that_is_stored_with_them_as_a_member()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");
        var request = LisbonTrip(new DateOnly(2031, 6, 1), new DateOnly(2031, 6, 7));
        using var arrangeContext = Factory.CreateContext<SocialDbContext>();
        var tripCountBefore = arrangeContext.Trips.Count();

        var response = await client.PostAsJsonAsync("/api/social/trips", request);

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var tripId = await response.Content.ReadFromJsonAsync<Guid>(JsonOptions);
        using var assertContext = Factory.CreateContext<SocialDbContext>();
        assertContext.Trips.Count().Should().Be(tripCountBefore + 1);
        var stored = assertContext.Trips.Single(trip => trip.Id == tripId);
        stored.OwnerId.Should().Be(WellKnownUsers.Explorer);
        stored.Name.Should().Be("Lisabon sa društvom");
        stored.Destination.Should().Be(new Destination("Lisabon", 38.7223, -9.1393));
        stored.Period.Should().Be(new TripPeriod(new DateOnly(2031, 6, 1), new DateOnly(2031, 6, 7)));
        stored.Members.Should().ContainSingle().Which.UserId.Should().Be(WellKnownUsers.Explorer);
    }

    [Fact]
    public async Task Trip_is_stored_together_with_the_invitations_of_the_chosen_friends()
    {
        var client = Factory.CreateClientFor(FollowSeed.SecondDemoExplorer, "explorer");
        var request = LisbonTrip(new DateOnly(2031, 6, 1), new DateOnly(2031, 6, 7)) with
        {
            InviteeIds = [FollowSeed.ThirdDemoExplorer]
        };

        var response = await client.PostAsJsonAsync("/api/social/trips", request);

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var tripId = await response.Content.ReadFromJsonAsync<Guid>(JsonOptions);
        using var assertContext = Factory.CreateContext<SocialDbContext>();
        var stored = assertContext.Trips.Single(trip => trip.Id == tripId);
        stored.Invitations.Should().ContainSingle().Which.UserId.Should().Be(FollowSeed.ThirdDemoExplorer);
        stored.Members.Should().ContainSingle().Which.UserId.Should().Be(FollowSeed.SecondDemoExplorer);
    }

    [Fact]
    public async Task Trip_is_not_stored_when_one_of_the_chosen_users_does_not_follow_the_creator_mutually()
    {
        var client = Factory.CreateClientFor(FollowSeed.SecondDemoExplorer, "explorer");
        var request = LisbonTrip(new DateOnly(2031, 6, 1), new DateOnly(2031, 6, 7)) with
        {
            InviteeIds = [FollowSeed.ThirdDemoExplorer, FollowSeed.DemoExplorer]
        };
        using var arrangeContext = Factory.CreateContext<SocialDbContext>();
        var tripCountBefore = arrangeContext.Trips.Count();

        var response = await client.PostAsJsonAsync("/api/social/trips", request);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        using var assertContext = Factory.CreateContext<SocialDbContext>();
        assertContext.Trips.Count().Should().Be(tripCountBefore);
    }

    [Fact]
    public async Task Trip_ending_before_it_starts_is_not_stored()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");
        var request = LisbonTrip(new DateOnly(2031, 6, 7), new DateOnly(2031, 6, 1));
        using var arrangeContext = Factory.CreateContext<SocialDbContext>();
        var tripCountBefore = arrangeContext.Trips.Count();

        var response = await client.PostAsJsonAsync("/api/social/trips", request);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        using var assertContext = Factory.CreateContext<SocialDbContext>();
        assertContext.Trips.Count().Should().Be(tripCountBefore);
    }

    [Fact]
    public async Task Anonymous_user_cannot_create_a_trip()
    {
        var client = Factory.CreateClient();
        var request = LisbonTrip(new DateOnly(2031, 6, 1), new DateOnly(2031, 6, 7));

        var response = await client.PostAsJsonAsync("/api/social/trips", request);

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Administrator_cannot_create_a_trip()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");
        var request = LisbonTrip(new DateOnly(2031, 6, 1), new DateOnly(2031, 6, 7));

        var response = await client.PostAsJsonAsync("/api/social/trips", request);

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task Creator_changes_the_name_and_dates_of_their_trip()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");
        var request = new UpdateTripDto("Produženi advent", new DateOnly(2031, 12, 9), new DateOnly(2031, 12, 16));

        var response = await client.PutAsJsonAsync($"/api/social/trips/{TripSeed.NamedViennaTrip.Id}", request);

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        using var assertContext = Factory.CreateContext<SocialDbContext>();
        var stored = assertContext.Trips.Single(trip => trip.Id == TripSeed.NamedViennaTrip.Id);
        stored.Name.Should().Be("Produženi advent");
        stored.Period.Should().Be(new TripPeriod(new DateOnly(2031, 12, 9), new DateOnly(2031, 12, 16)));
        stored.Destination.Should().Be(TripSeed.NamedViennaTrip.Destination);
    }

    [Fact]
    public async Task Changing_the_dates_removes_only_activities_outside_them_and_keeps_proposals_and_votes()
    {
        var client = Factory.CreateClientFor(FollowSeed.SecondDemoExplorer, "explorer");
        var trip = TripSeed.SecondDemoExplorersKarlovciTripWithThirdDemoExplorerAsMember;
        var remaining = ActivityProposalSeed.VineyardsInKarlovciVotedForByBothMembers;
        var removed = ActivityProposalSeed.ChapelInKarlovciVotedForByBothMembers;
        var proposalIds = ActivityProposalSeed.All
            .Where(proposal => proposal.TripId == trip.Id)
            .Select(proposal => proposal.Id);
        var request = new UpdateTripDto(trip.Name, new DateOnly(2031, 8, 21), new DateOnly(2031, 8, 24));

        var response = await client.PutAsJsonAsync($"/api/social/trips/{trip.Id}", request);

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        using var assertContext = Factory.CreateContext<SocialDbContext>();
        assertContext.TripSchedules.Single(schedule => schedule.TripId == trip.Id)
            .Activities.Select(activity => activity.ProposalId).Should().Equal(remaining.Id);
        assertContext.ActivityProposals.Where(proposal => proposal.TripId == trip.Id)
            .Select(proposal => proposal.Id).Should().BeEquivalentTo(proposalIds);
        assertContext.ActivityProposals.Single(proposal => proposal.Id == removed.Id)
            .Votes.Should().BeEquivalentTo(removed.Votes);
    }

    [Fact]
    public async Task Another_users_trip_is_not_changed()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");
        var request = new UpdateTripDto("Preuzeta Budimpešta", new DateOnly(2031, 9, 1), new DateOnly(2031, 9, 10));

        var response = await client.PutAsJsonAsync($"/api/social/trips/{TripSeed.SecondExplorersBudapestTrip.Id}", request);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        using var assertContext = Factory.CreateContext<SocialDbContext>();
        var stored = assertContext.Trips.Single(trip => trip.Id == TripSeed.SecondExplorersBudapestTrip.Id);
        stored.Name.Should().Be(TripSeed.SecondExplorersBudapestTrip.Name);
        stored.Period.Should().Be(TripSeed.SecondExplorersBudapestTrip.Period);
    }

    [Fact]
    public async Task Unknown_trip_cannot_be_changed()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");
        var request = new UpdateTripDto("Nepostojeće putovanje", new DateOnly(2031, 9, 1), new DateOnly(2031, 9, 10));
        int countBefore;
        using (var arrangeContext = Factory.CreateContext<SocialDbContext>())
        {
            countBefore = arrangeContext.Trips.Count();
        }

        var response = await client.PutAsJsonAsync($"/api/social/trips/{Guid.NewGuid()}", request);

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        using var assertContext = Factory.CreateContext<SocialDbContext>();
        assertContext.Trips.Count().Should().Be(countBefore);
    }

    [Fact]
    public async Task Anonymous_user_cannot_change_a_trip()
    {
        var client = Factory.CreateClient();
        var request = new UpdateTripDto("Produženi advent", new DateOnly(2031, 12, 9), new DateOnly(2031, 12, 16));

        var response = await client.PutAsJsonAsync($"/api/social/trips/{TripSeed.NamedViennaTrip.Id}", request);

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Administrator_cannot_change_a_trip()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");
        var request = new UpdateTripDto("Produženi advent", new DateOnly(2031, 12, 9), new DateOnly(2031, 12, 16));

        var response = await client.PutAsJsonAsync($"/api/social/trips/{TripSeed.NamedViennaTrip.Id}", request);

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task Deleted_trip_disappears_together_with_its_members()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");
        using var arrangeContext = Factory.CreateContext<SocialDbContext>();
        var tripCountBefore = arrangeContext.Trips.Count();
        var memberCountBefore = arrangeContext.Set<TripMember>().Count();

        var response = await client.DeleteAsync($"/api/social/trips/{TripSeed.NamedViennaTrip.Id}");

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        using var assertContext = Factory.CreateContext<SocialDbContext>();
        assertContext.Trips.Count().Should().Be(tripCountBefore - 1);
        assertContext.Trips.Any(trip => trip.Id == TripSeed.NamedViennaTrip.Id).Should().BeFalse();
        assertContext.Set<TripMember>().Count().Should().Be(memberCountBefore - TripSeed.NamedViennaTrip.Members.Count);
    }

    [Fact]
    public async Task Deleted_trip_disappears_together_with_its_activity_proposals()
    {
        var client = Factory.CreateClientFor(FollowSeed.SecondDemoExplorer, "explorer");
        var tripId = TripSeed.SecondDemoExplorersNoviSadTripWithThirdDemoExplorerAsMember.Id;
        var remainingProposalIds = ActivityProposalSeed.All
            .Where(proposal => proposal.TripId != tripId)
            .Select(proposal => proposal.Id);

        var response = await client.DeleteAsync($"/api/social/trips/{tripId}");

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        using var assertContext = Factory.CreateContext<SocialDbContext>();
        assertContext.Trips.Any(trip => trip.Id == tripId).Should().BeFalse();
        assertContext.ActivityProposals.Select(proposal => proposal.Id).Should().BeEquivalentTo(remainingProposalIds);
    }

    [Fact]
    public async Task Deleted_trip_disappears_together_with_its_schedule()
    {
        var client = Factory.CreateClientFor(FollowSeed.SecondDemoExplorer, "explorer");
        var tripId = TripSeed.SecondDemoExplorersKarlovciTripWithThirdDemoExplorerAsMember.Id;
        var remainingScheduleIds = TripScheduleSeed.All
            .Where(schedule => schedule.TripId != tripId)
            .Select(schedule => schedule.Id);

        var response = await client.DeleteAsync($"/api/social/trips/{tripId}");

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        using var assertContext = Factory.CreateContext<SocialDbContext>();
        assertContext.TripSchedules.Select(schedule => schedule.Id).Should().BeEquivalentTo(remainingScheduleIds);
    }

    [Fact]
    public async Task Another_users_trip_is_not_deleted()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");

        var response = await client.DeleteAsync($"/api/social/trips/{TripSeed.SecondExplorersBudapestTrip.Id}");

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        using var assertContext = Factory.CreateContext<SocialDbContext>();
        assertContext.Trips.Any(trip => trip.Id == TripSeed.SecondExplorersBudapestTrip.Id).Should().BeTrue();
    }

    [Fact]
    public async Task Unknown_trip_cannot_be_deleted()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");
        int countBefore;
        using (var arrangeContext = Factory.CreateContext<SocialDbContext>())
        {
            countBefore = arrangeContext.Trips.Count();
        }

        var response = await client.DeleteAsync($"/api/social/trips/{Guid.NewGuid()}");

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        using var assertContext = Factory.CreateContext<SocialDbContext>();
        assertContext.Trips.Count().Should().Be(countBefore);
    }

    [Fact]
    public async Task Anonymous_user_cannot_delete_a_trip()
    {
        var client = Factory.CreateClient();

        var response = await client.DeleteAsync($"/api/social/trips/{TripSeed.NamedViennaTrip.Id}");

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Administrator_cannot_delete_a_trip()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");

        var response = await client.DeleteAsync($"/api/social/trips/{TripSeed.NamedViennaTrip.Id}");

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }
}

using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using Shared.Tests;
using Social.Application.TripReading;
using Social.Tests.Integration.Seeds;
using Xunit;

namespace Social.Tests.Integration.TripReading;

public class TripReadingQueryTests : BaseIntegrationTest
{
    public TripReadingQueryTests(SocialApiFactory factory) : base(factory) { }

    [Fact]
    public async Task My_trip_list_contains_my_trips_and_not_those_of_others()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");
        var expectedIds = TripSeed.All
            .Where(trip => trip.OwnerId == WellKnownUsers.Explorer)
            .Select(trip => trip.Id);

        var trips = await client.GetFromJsonAsync<List<MyTripDto>>("/api/social/trips/mine", JsonOptions);

        trips!.Select(trip => trip.Id).Should().BeEquivalentTo(expectedIds);
        trips.Should().OnlyContain(trip => trip.IsCreator);
    }

    [Fact]
    public async Task Member_gets_the_basic_data_of_the_trip()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");
        var seeded = TripSeed.NamedViennaTrip;

        var trip = await client.GetFromJsonAsync<TripDto>($"/api/social/trips/{seeded.Id}", JsonOptions);

        trip!.Id.Should().Be(seeded.Id);
        trip.OwnerId.Should().Be(seeded.OwnerId);
        trip.Name.Should().Be(seeded.Name);
        trip.Destination.Name.Should().Be(seeded.Destination.Name);
        trip.Destination.Latitude.Should().Be(seeded.Destination.Latitude);
        trip.Destination.Longitude.Should().Be(seeded.Destination.Longitude);
        trip.StartDate.Should().Be(seeded.Period.StartDate);
        trip.EndDate.Should().Be(seeded.Period.EndDate);
    }

    [Fact]
    public async Task Member_gets_the_members_of_the_trip_with_their_emails()
    {
        var client = Factory.CreateClientFor(FollowSeed.ThirdDemoExplorer, "explorer");
        var seeded = TripSeed.SecondDemoExplorersParisTripWithThirdDemoExplorerAsMember;

        var trip = await client.GetFromJsonAsync<TripDto>($"/api/social/trips/{seeded.Id}", JsonOptions);

        trip!.Members.Should().BeEquivalentTo(
        [
            new TripMemberDto(FollowSeed.SecondDemoExplorer, FollowSeed.SecondDemoExplorerEmail),
            new TripMemberDto(FollowSeed.ThirdDemoExplorer, FollowSeed.ThirdDemoExplorerEmail)
        ]);
    }

    [Fact]
    public async Task User_who_is_not_a_member_does_not_get_the_trip()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.SecondExplorer, "explorer");

        var response = await client.GetAsync($"/api/social/trips/{TripSeed.NamedViennaTrip.Id}");

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }
}

using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using Games.Application.Challenges;
using Games.Application.GroupHuntAuthoring;
using Games.Domain.Challenges;
using Games.Domain.GroupHunts;
using Games.Infrastructure.Persistence;
using Games.Tests.Integration.Seeds;
using Shared.Tests;
using Xunit;

namespace Games.Tests.Integration.GroupHuntAuthoring;

public class GroupHuntAuthoringCommandTests : BaseIntegrationTest
{
    public GroupHuntAuthoringCommandTests(GamesApiFactory factory) : base(factory) { }

    private static GroupHuntDetailsDto CreateDetails(int minGroupSize = 2, int maxGroupSize = 4) =>
        new("Mostovi u grupi", "Potraga preko mostova.", new LocationDto(45.2575, 19.8620), "Kod stuba mosta",
            minGroupSize, maxGroupSize, 80);

    [Fact]
    public async Task Administrator_creates_a_draft_without_stations()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");
        var request = CreateDetails();
        using var arrangeContext = Factory.CreateContext<GamesDbContext>();
        var huntCountBefore = arrangeContext.GroupHunts.Count();

        var response = await client.PostAsJsonAsync("/api/games/group-hunts", request);

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var createdId = await response.Content.ReadFromJsonAsync<Guid>(JsonOptions);
        using var assertContext = Factory.CreateContext<GamesDbContext>();
        assertContext.GroupHunts.Count().Should().Be(huntCountBefore + 1);
        var stored = assertContext.GroupHunts.Single(hunt => hunt.Id == createdId);
        stored.Name.Should().Be(request.Name);
        stored.Description.Should().Be(request.Description);
        stored.Location.Should().Be(new Location(45.2575, 19.8620));
        stored.MeetingPointDescription.Should().Be(request.MeetingPointDescription);
        stored.MinGroupSize.Should().Be(2);
        stored.MaxGroupSize.Should().Be(4);
        stored.Xp.Should().Be(80);
        stored.Status.Should().Be(ChallengeStatus.Draft);
        stored.Stations.Should().BeEmpty();
    }

    [Fact]
    public async Task Hunt_with_an_invalid_group_size_is_not_stored()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");
        using var arrangeContext = Factory.CreateContext<GamesDbContext>();
        var huntCountBefore = arrangeContext.GroupHunts.Count();

        var response = await client.PostAsJsonAsync("/api/games/group-hunts", CreateDetails(1, 4));

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        using var assertContext = Factory.CreateContext<GamesDbContext>();
        assertContext.GroupHunts.Count().Should().Be(huntCountBefore);
    }

    [Fact]
    public async Task Anonymous_user_cannot_create_a_group_hunt()
    {
        var client = Factory.CreateClient();

        var response = await client.PostAsJsonAsync("/api/games/group-hunts", CreateDetails());

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Explorer_cannot_create_a_group_hunt()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");

        var response = await client.PostAsJsonAsync("/api/games/group-hunts", CreateDetails());

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task Edited_draft_is_stored_with_its_new_details()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");
        var request = CreateDetails(3, 5);

        var response = await client.PutAsJsonAsync($"/api/games/group-hunts/{GroupHuntSeed.DraftWithoutStationsOldTown.Id}", request);

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        using var assertContext = Factory.CreateContext<GamesDbContext>();
        var stored = assertContext.GroupHunts.Single(hunt => hunt.Id == GroupHuntSeed.DraftWithoutStationsOldTown.Id);
        stored.Name.Should().Be(request.Name);
        stored.Description.Should().Be(request.Description);
        stored.Location.Should().Be(new Location(45.2575, 19.8620));
        stored.MeetingPointDescription.Should().Be(request.MeetingPointDescription);
        stored.MinGroupSize.Should().Be(3);
        stored.MaxGroupSize.Should().Be(5);
        stored.Xp.Should().Be(80);
    }

    [Fact]
    public async Task Draft_edited_with_an_invalid_group_size_keeps_its_details()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");
        var seeded = GroupHuntSeed.DraftWithoutStationsOldTown;

        var response = await client.PutAsJsonAsync($"/api/games/group-hunts/{seeded.Id}", CreateDetails(2, 7));

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        using var assertContext = Factory.CreateContext<GamesDbContext>();
        var stored = assertContext.GroupHunts.Single(hunt => hunt.Id == seeded.Id);
        stored.Name.Should().Be(seeded.Name);
        stored.Location.Should().Be(seeded.Location);
        stored.MinGroupSize.Should().Be(seeded.MinGroupSize);
        stored.MaxGroupSize.Should().Be(seeded.MaxGroupSize);
        stored.Xp.Should().Be(seeded.Xp);
    }

    [Fact]
    public async Task Unknown_group_hunt_cannot_be_edited()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");

        var response = await client.PutAsJsonAsync($"/api/games/group-hunts/{Guid.NewGuid()}", CreateDetails());

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        using var assertContext = Factory.CreateContext<GamesDbContext>();
        assertContext.GroupHunts.Any(hunt => hunt.Name == "Mostovi u grupi").Should().BeFalse();
    }

    [Fact]
    public async Task Anonymous_user_cannot_edit_a_group_hunt()
    {
        var client = Factory.CreateClient();

        var response = await client.PutAsJsonAsync($"/api/games/group-hunts/{GroupHuntSeed.DraftWithoutStationsOldTown.Id}", CreateDetails());

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Explorer_cannot_edit_a_group_hunt()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");

        var response = await client.PutAsJsonAsync($"/api/games/group-hunts/{GroupHuntSeed.DraftWithoutStationsOldTown.Id}", CreateDetails());

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task Deleted_draft_no_longer_exists_together_with_its_stations()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");
        var stationIds = GroupHuntSeed.CompleteDraftFortress.Stations.Select(station => station.Id).ToList();
        using var arrangeContext = Factory.CreateContext<GamesDbContext>();
        var huntCountBefore = arrangeContext.GroupHunts.Count();

        var response = await client.DeleteAsync($"/api/games/group-hunts/{GroupHuntSeed.CompleteDraftFortress.Id}");

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        using var assertContext = Factory.CreateContext<GamesDbContext>();
        assertContext.GroupHunts.Count().Should().Be(huntCountBefore - 1);
        assertContext.GroupHunts.Any(hunt => hunt.Id == GroupHuntSeed.CompleteDraftFortress.Id).Should().BeFalse();
        assertContext.Set<Station>().Any(station => stationIds.Contains(station.Id)).Should().BeFalse();
    }

    [Fact]
    public async Task Published_group_hunt_cannot_be_deleted_and_remains()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");

        var response = await client.DeleteAsync($"/api/games/group-hunts/{GroupHuntSeed.PublishedCityCenter.Id}");

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        using var assertContext = Factory.CreateContext<GamesDbContext>();
        assertContext.GroupHunts.Any(hunt => hunt.Id == GroupHuntSeed.PublishedCityCenter.Id).Should().BeTrue();
    }

    [Fact]
    public async Task Unknown_group_hunt_cannot_be_deleted()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");
        using var arrangeContext = Factory.CreateContext<GamesDbContext>();
        var huntCountBefore = arrangeContext.GroupHunts.Count();

        var response = await client.DeleteAsync($"/api/games/group-hunts/{Guid.NewGuid()}");

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        using var assertContext = Factory.CreateContext<GamesDbContext>();
        assertContext.GroupHunts.Count().Should().Be(huntCountBefore);
    }

    [Fact]
    public async Task Anonymous_user_cannot_delete_a_group_hunt()
    {
        var client = Factory.CreateClient();

        var response = await client.DeleteAsync($"/api/games/group-hunts/{GroupHuntSeed.DraftWithoutStationsOldTown.Id}");

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Explorer_cannot_delete_a_group_hunt()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");

        var response = await client.DeleteAsync($"/api/games/group-hunts/{GroupHuntSeed.DraftWithoutStationsOldTown.Id}");

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }
}

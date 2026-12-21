using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using Games.Application.Challenges;
using Games.Application.GroupHuntStationAuthoring;
using Games.Domain.Challenges;
using Games.Domain.GroupHunts;
using Games.Infrastructure.Persistence;
using Games.Tests.Integration.Seeds;
using Shared.Tests;
using Xunit;

namespace Games.Tests.Integration.GroupHuntStationAuthoring;

public class GroupHuntStationAuthoringCommandTests : BaseIntegrationTest
{
    public GroupHuntStationAuthoringCommandTests(GamesApiFactory factory) : base(factory) { }

    private static StationContentDto CreateContent() =>
        new(new LocationDto(45.2590, 19.8580), 35, "/api/shared/images/nova-stanica.jpg",
            [new ClueDto("Crveni krov.", null), new ClueDto(null, "/api/shared/images/novi-trag.jpg")],
            new ClueDto("Kod ograde.", null));

    private static string StationUrl(GroupHunt hunt, int index) =>
        $"/api/games/group-hunts/{hunt.Id}/stations/{hunt.Stations[index].Id}";

    private List<Guid> ReadStationOrder(Guid huntId)
    {
        using var context = Factory.CreateContext<GamesDbContext>();
        return context.GroupHunts.Single(hunt => hunt.Id == huntId).Stations.Select(station => station.Id).ToList();
    }

    [Fact]
    public async Task Added_station_is_stored_at_the_end_of_the_hunt()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");
        var hunt = GroupHuntSeed.CompleteDraftFortress;

        var response = await client.PostAsJsonAsync($"/api/games/group-hunts/{hunt.Id}/stations", CreateContent());

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var stationId = await response.Content.ReadFromJsonAsync<Guid>(JsonOptions);
        using var assertContext = Factory.CreateContext<GamesDbContext>();
        var stations = assertContext.GroupHunts.Single(stored => stored.Id == hunt.Id).Stations;
        stations.Should().HaveCount(hunt.Stations.Count + 1);
        var added = stations[^1];
        added.Id.Should().Be(stationId);
        added.Number.Should().Be(hunt.Stations.Count + 1);
        added.Location.Should().Be(new Location(45.2590, 19.8580));
        added.RadiusInMeters.Should().Be(35);
        added.Photo.Should().Be("/api/shared/images/nova-stanica.jpg");
        added.Clues.Should().Equal(new Clue("Crveni krov.", null), new Clue(null, "/api/shared/images/novi-trag.jpg"));
        added.HelpClue.Should().Be(new Clue("Kod ograde.", null));
    }

    [Fact]
    public async Task Published_hunt_gets_no_new_station()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");
        var hunt = GroupHuntSeed.PublishedCityCenter;

        var response = await client.PostAsJsonAsync($"/api/games/group-hunts/{hunt.Id}/stations", CreateContent());

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        ReadStationOrder(hunt.Id).Should().Equal(hunt.Stations.Select(station => station.Id));
    }

    [Fact]
    public async Task Station_cannot_be_added_to_an_unknown_hunt()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");
        using var arrangeContext = Factory.CreateContext<GamesDbContext>();
        var stationCountBefore = arrangeContext.Set<Station>().Count();

        var response = await client.PostAsJsonAsync($"/api/games/group-hunts/{Guid.NewGuid()}/stations", CreateContent());

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        using var assertContext = Factory.CreateContext<GamesDbContext>();
        assertContext.Set<Station>().Count().Should().Be(stationCountBefore);
    }

    [Fact]
    public async Task Anonymous_user_cannot_add_a_station()
    {
        var client = Factory.CreateClient();

        var response = await client.PostAsJsonAsync($"/api/games/group-hunts/{GroupHuntSeed.CompleteDraftFortress.Id}/stations", CreateContent());

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Explorer_cannot_add_a_station()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");

        var response = await client.PostAsJsonAsync($"/api/games/group-hunts/{GroupHuntSeed.CompleteDraftFortress.Id}/stations", CreateContent());

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task Edited_station_is_stored_with_its_new_data()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");
        var hunt = GroupHuntSeed.CompleteDraftFortress;
        var station = hunt.Stations[1];

        var response = await client.PutAsJsonAsync(StationUrl(hunt, 1), CreateContent());

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        using var assertContext = Factory.CreateContext<GamesDbContext>();
        var stored = assertContext.Set<Station>().Single(stored => stored.Id == station.Id);
        stored.Number.Should().Be(station.Number);
        stored.Location.Should().Be(new Location(45.2590, 19.8580));
        stored.RadiusInMeters.Should().Be(35);
        stored.Photo.Should().Be("/api/shared/images/nova-stanica.jpg");
        stored.Clues.Should().Equal(new Clue("Crveni krov.", null), new Clue(null, "/api/shared/images/novi-trag.jpg"));
        stored.HelpClue.Should().Be(new Clue("Kod ograde.", null));
    }

    [Fact]
    public async Task Station_of_a_published_hunt_is_not_edited_and_keeps_its_data()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");
        var hunt = GroupHuntSeed.PublishedCityCenter;
        var station = hunt.Stations[0];

        var response = await client.PutAsJsonAsync(StationUrl(hunt, 0), CreateContent());

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        using var assertContext = Factory.CreateContext<GamesDbContext>();
        var stored = assertContext.Set<Station>().Single(stored => stored.Id == station.Id);
        stored.Location.Should().Be(station.Location);
        stored.RadiusInMeters.Should().Be(station.RadiusInMeters);
        stored.Photo.Should().Be(station.Photo);
        stored.Clues.Should().Equal(station.Clues);
        stored.HelpClue.Should().Be(station.HelpClue);
    }

    [Fact]
    public async Task Unknown_station_cannot_be_edited()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");
        var hunt = GroupHuntSeed.CompleteDraftFortress;

        var response = await client.PutAsJsonAsync($"/api/games/group-hunts/{hunt.Id}/stations/{Guid.NewGuid()}", CreateContent());

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        using var assertContext = Factory.CreateContext<GamesDbContext>();
        assertContext.Set<Station>().Any(station => station.Photo == "/api/shared/images/nova-stanica.jpg").Should().BeFalse();
    }

    [Fact]
    public async Task Anonymous_user_cannot_edit_a_station()
    {
        var client = Factory.CreateClient();

        var response = await client.PutAsJsonAsync(StationUrl(GroupHuntSeed.CompleteDraftFortress, 0), CreateContent());

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Explorer_cannot_edit_a_station()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");

        var response = await client.PutAsJsonAsync(StationUrl(GroupHuntSeed.CompleteDraftFortress, 0), CreateContent());

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task Removed_station_no_longer_exists()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");
        var hunt = GroupHuntSeed.CompleteDraftFortress;
        var stationId = hunt.Stations[1].Id;

        var response = await client.DeleteAsync(StationUrl(hunt, 1));

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        using var assertContext = Factory.CreateContext<GamesDbContext>();
        assertContext.Set<Station>().Any(station => station.Id == stationId).Should().BeFalse();
    }

    [Fact]
    public async Task Station_of_a_published_hunt_is_not_removed()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");
        var hunt = GroupHuntSeed.PublishedCityCenter;
        var stationId = hunt.Stations[1].Id;

        var response = await client.DeleteAsync(StationUrl(hunt, 1));

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        using var assertContext = Factory.CreateContext<GamesDbContext>();
        assertContext.Set<Station>().Any(station => station.Id == stationId).Should().BeTrue();
    }

    [Fact]
    public async Task Station_cannot_be_removed_from_an_unknown_hunt()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");
        var stationId = GroupHuntSeed.CompleteDraftFortress.Stations[1].Id;

        var response = await client.DeleteAsync($"/api/games/group-hunts/{Guid.NewGuid()}/stations/{stationId}");

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        using var assertContext = Factory.CreateContext<GamesDbContext>();
        assertContext.Set<Station>().Any(station => station.Id == stationId).Should().BeTrue();
    }

    [Fact]
    public async Task Anonymous_user_cannot_remove_a_station()
    {
        var client = Factory.CreateClient();

        var response = await client.DeleteAsync(StationUrl(GroupHuntSeed.CompleteDraftFortress, 1));

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Explorer_cannot_remove_a_station()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");

        var response = await client.DeleteAsync(StationUrl(GroupHuntSeed.CompleteDraftFortress, 1));

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task Station_moved_up_is_stored_before_its_neighbour()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");
        var hunt = GroupHuntSeed.CompleteDraftFortress;
        var ids = hunt.Stations.Select(station => station.Id).ToList();

        var response = await client.PostAsJsonAsync($"{StationUrl(hunt, 1)}/move", new MoveStationDto(StationMoveDirection.Up));

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        ReadStationOrder(hunt.Id).Should().Equal(ids[1], ids[0], ids[2]);
    }

    [Fact]
    public async Task First_station_does_not_move_up_and_the_order_stays()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");
        var hunt = GroupHuntSeed.CompleteDraftFortress;

        var response = await client.PostAsJsonAsync($"{StationUrl(hunt, 0)}/move", new MoveStationDto(StationMoveDirection.Up));

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        ReadStationOrder(hunt.Id).Should().Equal(hunt.Stations.Select(station => station.Id));
    }

    [Fact]
    public async Task Station_of_an_unknown_hunt_cannot_move()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");
        var hunt = GroupHuntSeed.CompleteDraftFortress;

        var response = await client.PostAsJsonAsync($"/api/games/group-hunts/{Guid.NewGuid()}/stations/{hunt.Stations[1].Id}/move",
            new MoveStationDto(StationMoveDirection.Up));

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        ReadStationOrder(hunt.Id).Should().Equal(hunt.Stations.Select(station => station.Id));
    }

    [Fact]
    public async Task Anonymous_user_cannot_move_a_station()
    {
        var client = Factory.CreateClient();

        var response = await client.PostAsJsonAsync($"{StationUrl(GroupHuntSeed.CompleteDraftFortress, 1)}/move",
            new MoveStationDto(StationMoveDirection.Up));

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Explorer_cannot_move_a_station()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");

        var response = await client.PostAsJsonAsync($"{StationUrl(GroupHuntSeed.CompleteDraftFortress, 1)}/move",
            new MoveStationDto(StationMoveDirection.Up));

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }
}

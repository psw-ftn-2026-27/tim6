using System.Net.Http.Json;
using FluentAssertions;
using Games.Application.Challenges;
using Games.Application.GroupHuntAuthoring;
using Games.Tests.Integration.Seeds;
using Shared.Tests;
using Xunit;

namespace Games.Tests.Integration.GroupHuntAuthoring;

public class GroupHuntAuthoringQueryTests : BaseIntegrationTest
{
    public GroupHuntAuthoringQueryTests(GamesApiFactory factory) : base(factory) { }

    [Fact]
    public async Task Administrator_sees_a_hunt_with_its_stations_in_order_and_their_clues()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");
        var seeded = GroupHuntSeed.CompleteDraftFortress;

        var hunt = await client.GetFromJsonAsync<GroupHuntDto>($"/api/games/group-hunts/{seeded.Id}", JsonOptions);

        var expectedStations = seeded.Stations.Select(station => new StationDto(
            station.Id,
            station.Number,
            new LocationDto(station.Location!.Latitude, station.Location.Longitude),
            station.RadiusInMeters,
            station.Photo,
            station.Clues.Select(clue => new ClueDto(clue.Text, clue.Photo)).ToList(),
            new ClueDto(station.HelpClue!.Text, station.HelpClue.Photo)));
        hunt!.Id.Should().Be(seeded.Id);
        hunt.Stations.Should().BeEquivalentTo(expectedStations,
            options => options.ComparingRecordsByMembers().WithStrictOrdering());
    }
}

using FluentAssertions;
using Games.Domain.Challenges;
using Games.Domain.GroupHunts;
using Shared.Domain.Exceptions;
using Xunit;

namespace Games.Tests.Unit.GroupHunts;

public class GroupHuntTests
{
    private const int MaxGroupSize = 3;

    private static GroupHunt CreateHunt()
    {
        var hunt = new GroupHunt("Tvrđava u troje", "Potraga po bedemima.", "Ispred sahat kule", 2, MaxGroupSize, 90);
        hunt.PlaceAt(new Location(45.2517, 19.8619));
        return hunt;
    }

    private static List<Clue> CreateClues(int count) =>
        Enumerable.Range(1, count).Select(index => new Clue($"Trag {index}", null)).ToList();

    private static StationContent CreateCompleteContent(int clueCount = MaxGroupSize) =>
        new(new Location(45.2522, 19.8628), 20, "/api/shared/images/stanica.jpg", CreateClues(clueCount),
            new Clue("Pomoćni trag", null));

    private static GroupHunt CreateHuntWithStations(int stationCount)
    {
        var hunt = CreateHunt();
        for (var i = 0; i < stationCount; i++)
        {
            hunt.AddStation(CreateCompleteContent());
        }
        return hunt;
    }

    private static GroupHunt CreatePublishedHunt()
    {
        var hunt = CreateHuntWithStations(3);
        hunt.Publish();
        return hunt;
    }

    [Theory]
    [InlineData(1, 6)]
    [InlineData(2, 7)]
    [InlineData(5, 4)]
    public void Group_size_outside_two_to_six_or_with_the_smallest_above_the_largest_is_rejected(int minGroupSize,
        int maxGroupSize)
    {
        var creation = () => new GroupHunt("Tvrđava", "Potraga.", "Ispred kule", minGroupSize, maxGroupSize, 90);

        creation.Should().Throw<DomainException>();
    }

    [Theory]
    [InlineData(2, 6)]
    [InlineData(4, 4)]
    public void Group_size_within_two_to_six_is_accepted(int minGroupSize, int maxGroupSize)
    {
        var hunt = new GroupHunt("Tvrđava", "Potraga.", "Ispred kule", minGroupSize, maxGroupSize, 90);

        hunt.MinGroupSize.Should().Be(minGroupSize);
        hunt.MaxGroupSize.Should().Be(maxGroupSize);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(101)]
    public void Xp_outside_one_to_a_hundred_is_rejected(int xp)
    {
        var creation = () => new GroupHunt("Tvrđava", "Potraga.", "Ispred kule", 2, 4, xp);

        creation.Should().Throw<DomainException>();
    }

    [Theory]
    [InlineData(1)]
    [InlineData(100)]
    public void Xp_within_one_to_a_hundred_is_accepted(int xp)
    {
        var hunt = new GroupHunt("Tvrđava", "Potraga.", "Ispred kule", 2, 4, xp);

        hunt.Xp.Should().Be(xp);
    }

    [Fact]
    public void Published_hunt_details_cannot_be_edited()
    {
        var hunt = CreatePublishedHunt();

        var edit = () => hunt.EditDetails("Nova tvrđava", "Nova potraga.", "Kod kapije", 2, 3, 50);

        edit.Should().Throw<DomainException>();
    }

    [Fact]
    public void Published_hunt_gets_no_new_station()
    {
        var hunt = CreatePublishedHunt();

        var adding = () => hunt.AddStation(CreateCompleteContent());

        adding.Should().Throw<DomainException>();
    }

    [Fact]
    public void Station_of_a_published_hunt_cannot_be_edited()
    {
        var hunt = CreatePublishedHunt();

        var edit = () => hunt.EditStation(hunt.Stations[0].Id, CreateCompleteContent());

        edit.Should().Throw<DomainException>();
    }

    [Fact]
    public void Station_of_a_published_hunt_cannot_be_removed()
    {
        var hunt = CreatePublishedHunt();

        var removal = () => hunt.RemoveStation(hunt.Stations[0].Id);

        removal.Should().Throw<DomainException>();
    }

    [Fact]
    public void Station_of_a_published_hunt_cannot_move()
    {
        var hunt = CreatePublishedHunt();

        var move = () => hunt.MoveStationUp(hunt.Stations[1].Id);

        move.Should().Throw<DomainException>();
    }

    [Fact]
    public void Three_added_stations_are_numbered_one_to_three()
    {
        var hunt = CreateHuntWithStations(3);

        hunt.Stations.Select(station => station.Number).Should().Equal(1, 2, 3);
    }

    [Fact]
    public void Removing_the_middle_station_leaves_stations_one_and_two()
    {
        var hunt = CreateHuntWithStations(3);
        var first = hunt.Stations[0];
        var last = hunt.Stations[2];

        hunt.RemoveStation(hunt.Stations[1].Id);

        hunt.Stations.Should().Equal(first, last);
        hunt.Stations.Select(station => station.Number).Should().Equal(1, 2);
    }

    [Fact]
    public void Second_station_moved_up_swaps_its_number_with_the_first()
    {
        var hunt = CreateHuntWithStations(3);
        var first = hunt.Stations[0];
        var second = hunt.Stations[1];

        hunt.MoveStationUp(second.Id);

        second.Number.Should().Be(1);
        first.Number.Should().Be(2);
    }

    [Fact]
    public void First_station_cannot_move_up()
    {
        var hunt = CreateHuntWithStations(3);

        var move = () => hunt.MoveStationUp(hunt.Stations[0].Id);

        move.Should().Throw<DomainException>();
    }

    [Fact]
    public void Last_station_cannot_move_down()
    {
        var hunt = CreateHuntWithStations(3);

        var move = () => hunt.MoveStationDown(hunt.Stations[2].Id);

        move.Should().Throw<DomainException>();
    }

    [Fact]
    public void Station_with_a_radius_of_zero_is_rejected()
    {
        var hunt = CreateHunt();

        var adding = () => hunt.AddStation(new StationContent(new Location(45.2522, 19.8628), 0,
            "/api/shared/images/stanica.jpg", CreateClues(MaxGroupSize), new Clue("Pomoćni trag", null)));

        adding.Should().Throw<DomainException>();
    }

    [Fact]
    public void Hunt_with_two_stations_cannot_be_published()
    {
        var hunt = CreateHuntWithStations(2);

        var publishing = () => hunt.Publish();

        publishing.Should().Throw<DomainException>();
    }

    [Fact]
    public void Hunt_with_three_complete_stations_is_published()
    {
        var hunt = CreateHuntWithStations(3);

        hunt.Publish();

        hunt.Status.Should().Be(ChallengeStatus.Published);
    }

    [Theory]
    [InlineData(false, true, true, true)]
    [InlineData(true, false, true, true)]
    [InlineData(true, true, false, true)]
    [InlineData(true, true, true, false)]
    public void Hunt_whose_station_lacks_a_location_radius_photo_or_help_clue_cannot_be_published(bool hasLocation,
        bool hasRadius, bool hasPhoto, bool hasHelpClue)
    {
        var hunt = CreateHuntWithStations(2);
        hunt.AddStation(new StationContent(
            hasLocation ? new Location(45.2522, 19.8628) : null,
            hasRadius ? 20 : null,
            hasPhoto ? "/api/shared/images/stanica.jpg" : null,
            CreateClues(MaxGroupSize),
            hasHelpClue ? new Clue("Pomoćni trag", null) : null));

        var publishing = () => hunt.Publish();

        publishing.Should().Throw<DomainException>();
    }

    [Fact]
    public void Station_with_fewer_clues_than_the_largest_group_prevents_publishing()
    {
        var hunt = CreateHuntWithStations(2);
        hunt.AddStation(CreateCompleteContent(MaxGroupSize - 1));

        var publishing = () => hunt.Publish();

        publishing.Should().Throw<DomainException>();
    }

    [Fact]
    public void Station_with_as_many_clues_as_the_largest_group_allows_publishing()
    {
        var hunt = CreateHuntWithStations(2);
        hunt.AddStation(CreateCompleteContent(MaxGroupSize));

        hunt.Publish();

        hunt.Status.Should().Be(ChallengeStatus.Published);
    }

    [Fact]
    public void Larger_largest_group_after_adding_stations_prevents_publishing_until_clues_are_added()
    {
        var hunt = CreateHuntWithStations(3);
        hunt.EditDetails("Tvrđava u troje", "Potraga po bedemima.", "Ispred sahat kule", 2, MaxGroupSize + 1, 90);

        var publishing = () => hunt.Publish();

        publishing.Should().Throw<DomainException>();
    }

    [Fact]
    public void Published_group_hunt_accepts_players()
    {
        var hunt = CreatePublishedHunt();

        var check = () => hunt.EnsureAcceptsPlayers();

        check.Should().NotThrow();
    }

    [Fact]
    public void Retired_group_hunt_no_longer_accepts_players()
    {
        var hunt = CreatePublishedHunt();
        hunt.Retire();

        var check = () => hunt.EnsureAcceptsPlayers();

        check.Should().Throw<DomainException>();
    }
}

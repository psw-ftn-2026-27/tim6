using FluentAssertions;
using Games.Domain.Challenges;
using Games.Domain.GroupHuntRuns;
using Games.Domain.GroupHunts;
using Shared.Domain.Exceptions;
using Xunit;

namespace Games.Tests.Unit.GroupHuntRuns;

public class GroupHuntRunTests
{
    private static readonly DateTime FormedAt = new(2026, 12, 11, 10, 0, 0, DateTimeKind.Utc);
    private static readonly Guid First = Guid.NewGuid();
    private static readonly Guid Second = Guid.NewGuid();
    private const int Radius = 30;

    // The first station has five clues, so two members get three and two; the others have two.
    private static GroupHunt CreatePublishedHunt()
    {
        var hunt = new GroupHunt("Centar u grupi", "Potraga po trgovima.", "Ispred katedrale", 2, 2, 100);
        hunt.PlaceAt(new Location(45.2553, 19.8449));
        hunt.AddStation(new StationContent(StationLocation(1), Radius, "/api/shared/images/stanica-1.jpg",
            [new Clue("Prvi.", null), new Clue("Drugi.", null), new Clue("Treći.", null),
                new Clue("Četvrti.", null), new Clue("Peti.", null)],
            new Clue("Pomoćni.", null)));
        hunt.AddStation(new StationContent(StationLocation(2), Radius, "/api/shared/images/stanica-2.jpg",
            [new Clue("Kod česme.", null), new Clue("Ispod sata.", null)], new Clue("Pomoćni.", null)));
        hunt.AddStation(new StationContent(StationLocation(3), Radius, "/api/shared/images/stanica-3.jpg",
            [new Clue("Uz reku.", null), new Clue("Kod mosta.", null)], new Clue("Pomoćni.", null)));
        hunt.Publish();
        return hunt;
    }

    private static Location StationLocation(int number) => new(45.2561 + number * 0.001, 19.8432);

    // A point due north of the station, the given distance away.
    private static Location PointNear(int station, double meters) =>
        new(StationLocation(station).Latitude + meters * 180 / (Math.PI * 6_371_000), StationLocation(station).Longitude);

    private static GroupHuntRun CreateRun(GroupHunt hunt) => new(hunt, [First, Second], FormedAt, new Random(7));

    // Both members arrive at the active station a minute apart, so it is found.
    private static void FindStation(GroupHuntRun run, GroupHunt hunt, DateTime at)
    {
        var station = run.ActiveStationNumber;
        run.CheckIn(new CheckInRequest(First, PointNear(station, 0), at), hunt, new Random(7));
        run.CheckIn(new CheckInRequest(Second, PointNear(station, 0), at.AddMinutes(1)), hunt, new Random(7));
    }

    [Fact]
    public void Group_that_forms_shares_every_clue_of_the_first_station_evenly_among_its_members()
    {
        var hunt = CreatePublishedHunt();

        var run = CreateRun(hunt);

        run.AssignedClues.Select(assigned => assigned.Clue).Should().BeEquivalentTo(hunt.Stations[0].Clues);
        run.AssignedClues.GroupBy(assigned => assigned.TouristId).Select(clues => clues.Count())
            .Should().BeEquivalentTo([3, 2]);
    }

    [Fact]
    public void Arrival_just_inside_the_radius_of_the_active_station_is_recorded()
    {
        var hunt = CreatePublishedHunt();
        var run = CreateRun(hunt);

        run.CheckIn(new CheckInRequest(First, PointNear(1, Radius - 1), FormedAt.AddMinutes(10)), hunt, new Random(7));

        run.Arrivals.Should().ContainSingle(arrival => arrival.TouristId == First);
    }

    [Fact]
    public void Arrival_just_outside_the_radius_of_the_active_station_is_rejected_and_nothing_is_recorded()
    {
        var hunt = CreatePublishedHunt();
        var run = CreateRun(hunt);

        var checkIn = () => run.CheckIn(new CheckInRequest(First, PointNear(1, Radius + 1), FormedAt.AddMinutes(10)), hunt, new Random(7));

        checkIn.Should().Throw<DomainException>();
        run.Arrivals.Should().BeEmpty();
    }

    [Fact]
    public void Second_arrival_of_the_same_member_does_not_find_the_station()
    {
        var hunt = CreatePublishedHunt();
        var run = CreateRun(hunt);
        run.CheckIn(new CheckInRequest(First, PointNear(1, 0), FormedAt.AddMinutes(10)), hunt, new Random(7));

        var result = run.CheckIn(new CheckInRequest(First, PointNear(1, 0), FormedAt.AddMinutes(11)), hunt, new Random(7));

        result.Should().Be(CheckInResult.Waiting);
        run.FoundStations.Should().BeEmpty();
    }

    [Fact]
    public void Newer_arrival_of_a_member_replaces_the_earlier_one_and_still_finds_the_station_with_another_member()
    {
        var hunt = CreatePublishedHunt();
        var run = CreateRun(hunt);
        run.CheckIn(new CheckInRequest(First, PointNear(1, 0), FormedAt.AddMinutes(10)), hunt, new Random(7));
        run.CheckIn(new CheckInRequest(First, PointNear(1, 0), FormedAt.AddMinutes(14)), hunt, new Random(7));

        var result = run.CheckIn(new CheckInRequest(Second, PointNear(1, 0), FormedAt.AddMinutes(17)), hunt, new Random(7));

        result.Should().Be(CheckInResult.StationFound);
    }

    [Fact]
    public void Arrival_with_a_valid_arrival_of_another_member_finds_the_station()
    {
        var hunt = CreatePublishedHunt();
        var run = CreateRun(hunt);
        run.CheckIn(new CheckInRequest(First, PointNear(1, 0), FormedAt.AddMinutes(10)), hunt, new Random(7));

        var result = run.CheckIn(new CheckInRequest(Second, PointNear(1, 0), FormedAt.AddMinutes(14)), hunt, new Random(7));

        result.Should().Be(CheckInResult.StationFound);
    }

    [Fact]
    public void Arrival_with_an_expired_arrival_of_another_member_does_not_find_the_station()
    {
        var hunt = CreatePublishedHunt();
        var run = CreateRun(hunt);
        run.CheckIn(new CheckInRequest(First, PointNear(1, 0), FormedAt.AddMinutes(10)), hunt, new Random(7));

        var result = run.CheckIn(new CheckInRequest(Second, PointNear(1, 0), FormedAt.AddMinutes(16)), hunt, new Random(7));

        result.Should().Be(CheckInResult.Waiting);
        run.FoundStations.Should().BeEmpty();
    }

    [Fact]
    public void Arrival_of_a_tourist_who_is_not_a_member_is_rejected()
    {
        var hunt = CreatePublishedHunt();
        var run = CreateRun(hunt);

        var checkIn = () => run.CheckIn(new CheckInRequest(Guid.NewGuid(), PointNear(1, 0), FormedAt.AddMinutes(10)), hunt, new Random(7));

        checkIn.Should().Throw<DomainException>();
    }

    [Fact]
    public void Arrival_in_a_completed_run_is_rejected()
    {
        var hunt = CreatePublishedHunt();
        var run = CreateRun(hunt);
        FindStation(run, hunt, FormedAt.AddMinutes(10));
        FindStation(run, hunt, FormedAt.AddMinutes(20));
        FindStation(run, hunt, FormedAt.AddMinutes(30));

        var checkIn = () => run.CheckIn(new CheckInRequest(First, PointNear(3, 0), FormedAt.AddMinutes(40)), hunt, new Random(7));

        checkIn.Should().Throw<DomainException>();
    }

    [Fact]
    public void Arrival_with_a_hunt_other_than_the_hunt_of_the_run_is_rejected()
    {
        var hunt = CreatePublishedHunt();
        var run = CreateRun(hunt);

        var checkIn = () => run.CheckIn(new CheckInRequest(First, PointNear(1, 0), FormedAt.AddMinutes(10)), CreatePublishedHunt(), new Random(7));

        checkIn.Should().Throw<DomainException>();
    }

    [Fact]
    public void Found_station_is_among_the_found_ones_its_arrivals_are_cleared_and_the_members_get_the_clues_of_the_next_station()
    {
        var hunt = CreatePublishedHunt();
        var run = CreateRun(hunt);
        var foundAt = FormedAt.AddMinutes(11);
        run.CheckIn(new CheckInRequest(First, PointNear(1, 0), FormedAt.AddMinutes(10)), hunt, new Random(7));

        run.CheckIn(new CheckInRequest(Second, PointNear(1, 0), foundAt), hunt, new Random(7));

        run.FoundStations.Should().Equal(new FoundStation(1, foundAt));
        run.Arrivals.Should().BeEmpty();
        run.ActiveStationNumber.Should().Be(2);
        run.AssignedClues.Select(assigned => assigned.Clue).Should().BeEquivalentTo(hunt.Stations[1].Clues);
    }

    [Fact]
    public void Finding_the_last_station_completes_the_run_successfully_at_that_moment()
    {
        var hunt = CreatePublishedHunt();
        var run = CreateRun(hunt);
        FindStation(run, hunt, FormedAt.AddMinutes(10));
        FindStation(run, hunt, FormedAt.AddMinutes(20));
        var completedAt = FormedAt.AddMinutes(31);
        run.CheckIn(new CheckInRequest(First, PointNear(3, 0), FormedAt.AddMinutes(30)), hunt, new Random(7));

        var result = run.CheckIn(new CheckInRequest(Second, PointNear(3, 0), completedAt), hunt, new Random(7));

        result.Should().Be(CheckInResult.HuntCompleted);
        run.Status.Should().Be(GroupHuntRunStatus.Succeeded);
        run.CompletedAt.Should().Be(completedAt);
    }

    [Fact]
    public void Run_in_progress_keeps_its_members_busy_shortly_before_three_hours_after_forming()
    {
        var run = CreateRun(CreatePublishedHunt());

        var busy = run.KeepsMembersBusyAt(FormedAt.AddHours(3).AddSeconds(-1));

        busy.Should().BeTrue();
    }

    [Fact]
    public void Run_in_progress_no_longer_keeps_its_members_busy_three_hours_after_forming()
    {
        var run = CreateRun(CreatePublishedHunt());

        var busy = run.KeepsMembersBusyAt(FormedAt.AddHours(3));

        busy.Should().BeFalse();
    }

    [Fact]
    public void Run_completed_successfully_no_longer_keeps_its_members_busy()
    {
        var hunt = CreatePublishedHunt();
        var run = CreateRun(hunt);
        FindStation(run, hunt, FormedAt.AddMinutes(10));
        FindStation(run, hunt, FormedAt.AddMinutes(20));
        FindStation(run, hunt, FormedAt.AddMinutes(30));

        var busy = run.KeepsMembersBusyAt(FormedAt.AddMinutes(40));

        busy.Should().BeFalse();
    }

    [Fact]
    public void Waiting_shows_only_the_valid_arrival_with_its_remaining_time()
    {
        var hunt = CreatePublishedHunt();
        var run = CreateRun(hunt);
        run.CheckIn(new CheckInRequest(First, PointNear(1, 0), FormedAt.AddMinutes(10)), hunt, new Random(7));
        run.CheckIn(new CheckInRequest(Second, PointNear(1, 0), FormedAt.AddMinutes(16)), hunt, new Random(7));
        var now = FormedAt.AddMinutes(17);

        var waiting = run.WaitingArrivals(now);

        waiting.Should().ContainSingle(arrival => arrival.TouristId == Second);
        waiting[0].RemainingAt(now).Should().Be(TimeSpan.FromMinutes(4));
    }
}

using FluentAssertions;
using Games.Domain.ChallengeProgresses;
using Games.Domain.Challenges;
using Games.Domain.GroupHunts;
using Games.Domain.HuntWaitingRooms;
using Shared.Domain.Exceptions;
using Xunit;

namespace Games.Tests.Unit.HuntWaitingRooms;

public class GroupHuntJoinerTests
{
    private static readonly DateTime Start = new(2026, 12, 11, 10, 0, 0, DateTimeKind.Utc);
    private static readonly Location MeetingPoint = new(45.2553, 19.8449);
    private static readonly Guid Tourist = Guid.NewGuid();

    private readonly GroupHuntJoiner _joiner = new();

    // Which hunts accept players is a rule of GroupHunt, tested in GroupHuntTests; the joiner test only
    // checks that joining asks it.
    private static GroupHunt CreatePublishedHunt()
    {
        var hunt = new GroupHunt("Centar u grupi", "Potraga po trgovima.", "Ispred katedrale", 2, 2, 100);
        hunt.PlaceAt(MeetingPoint);
        for (var i = 0; i < 3; i++)
        {
            hunt.AddStation(new StationContent(new Location(45.2561, 19.8432), 30, "/api/shared/images/stanica.jpg",
                [new Clue("Prvi trag.", null), new Clue("Drugi trag.", null)], new Clue("Pomoćni trag.", null)));
        }
        hunt.Publish();
        return hunt;
    }

    // A point due north of the meeting point, the given distance away.
    private static Location PointAt(double meters) =>
        new(MeetingPoint.Latitude + meters * 180 / (Math.PI * 6_371_000), MeetingPoint.Longitude);

    [Fact]
    public void Explorer_99_m_from_the_meeting_point_joins_the_waiting_room()
    {
        var hunt = CreatePublishedHunt();
        var room = new HuntWaitingRoom(hunt);

        _joiner.Join(hunt, room, [], null, new JoinRequest(Tourist, PointAt(99), Start));

        room.IsCounted(Tourist, Start).Should().BeTrue();
    }

    [Fact]
    public void Explorer_101_m_from_the_meeting_point_is_rejected()
    {
        var hunt = CreatePublishedHunt();
        var room = new HuntWaitingRoom(hunt);

        var join = () => _joiner.Join(hunt, room, [], null, new JoinRequest(Tourist, PointAt(101), Start));

        join.Should().Throw<DomainException>();
    }

    [Fact]
    public void Explorer_counted_in_another_waiting_room_is_rejected()
    {
        var hunt = CreatePublishedHunt();
        var room = new HuntWaitingRoom(hunt);
        var otherRoom = new HuntWaitingRoom(CreatePublishedHunt());
        otherRoom.Join(Tourist, Start);

        var join = () => _joiner.Join(hunt, room, [otherRoom], null, new JoinRequest(Tourist, MeetingPoint, Start.AddMinutes(1)));

        join.Should().Throw<DomainException>();
    }

    [Fact]
    public void Explorer_no_longer_counted_in_another_waiting_room_joins()
    {
        var hunt = CreatePublishedHunt();
        var room = new HuntWaitingRoom(hunt);
        var otherRoom = new HuntWaitingRoom(CreatePublishedHunt());
        otherRoom.Join(Tourist, Start);

        _joiner.Join(hunt, room, [otherRoom], null, new JoinRequest(Tourist, MeetingPoint, Start.AddMinutes(3)));

        room.IsCounted(Tourist, Start.AddMinutes(3)).Should().BeTrue();
    }

    [Fact]
    public void Explorer_joining_a_retired_hunt_is_rejected_and_does_not_enter_the_room()
    {
        var hunt = CreatePublishedHunt();
        var room = new HuntWaitingRoom(hunt);
        hunt.Retire();

        var join = () => _joiner.Join(hunt, room, [], null, new JoinRequest(Tourist, MeetingPoint, Start));

        join.Should().Throw<DomainException>();
        room.Waiters.Should().BeEmpty();
    }

    [Fact]
    public void Explorer_who_completed_the_hunt_is_rejected()
    {
        var hunt = CreatePublishedHunt();
        var room = new HuntWaitingRoom(hunt);
        var progress = new ChallengeProgress(hunt.Id, Tourist);
        progress.RecordResult(hunt.Xp, true, Start.AddDays(-1));

        var join = () => _joiner.Join(hunt, room, [], progress, new JoinRequest(Tourist, MeetingPoint, Start));

        join.Should().Throw<DomainException>();
    }
}

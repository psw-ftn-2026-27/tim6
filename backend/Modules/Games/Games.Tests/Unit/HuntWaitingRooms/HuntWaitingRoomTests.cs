using FluentAssertions;
using Games.Domain.Challenges;
using Games.Domain.GroupHunts;
using Games.Domain.HuntWaitingRooms;
using Shared.Domain.Exceptions;
using Xunit;

namespace Games.Tests.Unit.HuntWaitingRooms;

public class HuntWaitingRoomTests
{
    private static readonly DateTime Start = new(2026, 12, 11, 10, 0, 0, DateTimeKind.Utc);
    private static readonly Location MeetingPoint = new(45.2553, 19.8449);
    private static readonly Guid First = Guid.NewGuid();
    private static readonly Guid Second = Guid.NewGuid();
    private static readonly Guid Third = Guid.NewGuid();
    private static readonly Guid Fourth = Guid.NewGuid();
    private static readonly Guid Stale = Guid.NewGuid();

    private static HuntWaitingRoom CreateRoom(int minGroupSize = 2, int maxGroupSize = 4)
    {
        var hunt = new GroupHunt("Centar u grupi", "Potraga po trgovima.", "Ispred katedrale", minGroupSize,
            maxGroupSize, 100);
        hunt.PlaceAt(MeetingPoint);
        return new HuntWaitingRoom(hunt);
    }

    // A point due north of the meeting point, the given distance away.
    private static Location PointAt(double meters) =>
        new(MeetingPoint.Latitude + meters * 180 / (Math.PI * 6_371_000), MeetingPoint.Longitude);

    [Theory]
    [InlineData(119, true)]
    [InlineData(120, false)]
    [InlineData(121, false)]
    public void Waiter_is_counted_only_while_their_last_signal_is_younger_than_two_minutes(int secondsLater,
        bool counted)
    {
        var room = CreateRoom();
        room.Join(First, Start);

        var isCounted = room.IsCounted(First, Start.AddSeconds(secondsLater));

        isCounted.Should().Be(counted);
    }

    [Fact]
    public void Signal_from_99_m_of_the_meeting_point_moves_the_last_signal()
    {
        var room = CreateRoom();
        room.Join(First, Start);

        room.Signal(First, PointAt(99), Start.AddMinutes(1));

        room.Waiters.Should().ContainSingle().Which.LastSignalAt.Should().Be(Start.AddMinutes(1));
    }

    [Fact]
    public void Signal_from_101_m_of_the_meeting_point_makes_the_waiter_leave_the_room()
    {
        var room = CreateRoom();
        room.Join(First, Start);

        room.Signal(First, PointAt(101), Start.AddMinutes(1));

        room.Waiters.Should().BeEmpty();
    }

    [Fact]
    public void Signal_of_a_waiter_whose_last_signal_is_too_old_is_rejected()
    {
        var room = CreateRoom();
        room.Join(First, Start);

        var signal = () => room.Signal(First, MeetingPoint, Start.AddMinutes(3));

        signal.Should().Throw<DomainException>();
    }

    [Fact]
    public void Signal_of_an_explorer_who_is_not_in_the_room_is_rejected()
    {
        var room = CreateRoom();
        room.Join(First, Start);

        var signal = () => room.Signal(Second, MeetingPoint, Start.AddMinutes(1));

        signal.Should().Throw<DomainException>();
    }

    [Fact]
    public void New_explorer_joins_at_the_end_of_the_line_and_one_who_comes_back_joins_as_new_at_the_end()
    {
        var room = CreateRoom(maxGroupSize: 6);
        room.Join(First, Start);
        room.Join(Second, Start.AddMinutes(1));

        room.Join(First, Start.AddMinutes(2));

        room.Waiters.Select(waiter => waiter.TouristId).Should().Equal(Second, First);
        room.Waiters.Last().JoinedAt.Should().Be(Start.AddMinutes(2));
    }

    [Fact]
    public void Waiting_count_leaves_out_waiters_whose_last_signal_is_too_old()
    {
        var room = CreateRoom();
        room.Join(Stale, Start);
        room.Join(First, Start.AddMinutes(3));

        var count = room.CountWaiting(Start.AddMinutes(3));

        count.Should().Be(1);
    }

    [Fact]
    public void Full_group_of_the_first_counted_waiters_leaves_the_room_and_stops_the_deadline_while_stale_waiters_take_no_place()
    {
        var room = CreateRoom(minGroupSize: 2, maxGroupSize: 3);
        room.Join(Stale, Start);
        room.Join(First, Start.AddMinutes(5));
        room.Join(Second, Start.AddMinutes(5).AddSeconds(1));

        var outcome = room.Join(Third, Start.AddMinutes(5).AddSeconds(2));

        outcome.Members.Should().Equal(First, Second, Third);
        room.Waiters.Select(waiter => waiter.TouristId).Should().Equal(Stale);
        room.FormationDeadline.Should().BeNull();
    }

    [Fact]
    public void Deadline_starts_when_the_smallest_group_is_counted_and_the_room_reports_it()
    {
        var room = CreateRoom(minGroupSize: 2, maxGroupSize: 4);
        room.Join(First, Start);

        var outcome = room.Join(Second, Start.AddMinutes(1));

        outcome.StartedDeadline.Should().Be(Start.AddMinutes(11));
        room.FormationDeadline.Should().Be(Start.AddMinutes(11));
    }

    [Fact]
    public void Running_deadline_does_not_move_when_another_waiter_joins()
    {
        var room = CreateRoom(minGroupSize: 2, maxGroupSize: 4);
        room.Join(First, Start);
        room.Join(Second, Start.AddMinutes(1));

        var outcome = room.Join(Third, Start.AddMinutes(2));

        outcome.StartedDeadline.Should().BeNull();
        room.FormationDeadline.Should().Be(Start.AddMinutes(11));
    }

    // The first waiter joins ten minutes ahead, so both are counted when the second starts the
    // deadline at minute 1; the second comes back at minute 10, so both are counted when it expires.
    [Fact]
    public void Expired_deadline_with_the_smallest_group_counted_forms_the_group_in_joining_order()
    {
        var room = CreateRoom(minGroupSize: 2, maxGroupSize: 4);
        room.Join(First, Start.AddMinutes(10));
        room.Join(Second, Start.AddMinutes(1));
        room.Join(Second, Start.AddMinutes(10).AddSeconds(1));

        var outcome = room.FormGroupAtDeadline(true, Start.AddMinutes(11));

        outcome.Members.Should().Equal(First, Second);
        room.Waiters.Should().BeEmpty();
        room.FormationDeadline.Should().BeNull();
    }

    [Fact]
    public void Expired_deadline_with_too_few_counted_waiters_forms_no_group_and_stops()
    {
        var room = CreateRoom(minGroupSize: 2, maxGroupSize: 4);
        room.Join(First, Start);
        room.Join(Second, Start.AddMinutes(1));

        var outcome = room.FormGroupAtDeadline(true, Start.AddMinutes(11));

        outcome.GroupFormed.Should().BeFalse();
        room.FormationDeadline.Should().BeNull();
        room.Waiters.Select(waiter => waiter.TouristId).Should().Contain([First, Second]);
    }

    [Fact]
    public void Deadline_that_has_not_expired_yet_forms_no_group()
    {
        var room = CreateRoom(minGroupSize: 2, maxGroupSize: 4);
        room.Join(First, Start);
        room.Join(Second, Start.AddMinutes(1));

        var outcome = room.FormGroupAtDeadline(true, Start.AddMinutes(10));

        outcome.GroupFormed.Should().BeFalse();
        room.FormationDeadline.Should().Be(Start.AddMinutes(11));
        room.Waiters.Should().HaveCount(2);
    }

    [Fact]
    public void Closed_room_has_no_waiters_and_no_running_deadline()
    {
        var room = CreateRoom(minGroupSize: 2, maxGroupSize: 4);
        room.Join(First, Start);
        room.Join(Second, Start.AddMinutes(1));

        room.Close();

        room.Waiters.Should().BeEmpty();
        room.FormationDeadline.Should().BeNull();
    }

    [Fact]
    public void Waiter_who_leaves_below_the_smallest_group_cancels_the_running_deadline_and_the_room_reports_it()
    {
        var room = CreateRoom(minGroupSize: 2, maxGroupSize: 4);
        room.Join(First, Start);
        room.Join(Second, Start.AddMinutes(1));

        var outcome = room.Leave(First, Start.AddMinutes(2));

        outcome.CancelledDeadline.Should().BeTrue();
        room.FormationDeadline.Should().BeNull();
    }

    [Fact]
    public void Deadline_of_waiters_who_left_does_not_form_a_group_of_those_who_came_just_before_it_would_expire()
    {
        var room = CreateRoom(minGroupSize: 2, maxGroupSize: 4);
        room.Join(First, Start);
        room.Join(Second, Start);
        room.Leave(First, Start.AddMinutes(1));
        room.Leave(Second, Start.AddMinutes(1));
        room.Join(Third, Start.AddMinutes(9).AddSeconds(30));
        room.Join(Fourth, Start.AddMinutes(9).AddSeconds(30));

        var outcome = room.FormGroupAtDeadline(true, Start.AddMinutes(10));

        outcome.GroupFormed.Should().BeFalse();
        room.FormationDeadline.Should().Be(Start.AddMinutes(19).AddSeconds(30));
    }

    [Fact]
    public void Room_without_a_running_deadline_forms_no_group_at_the_deadline()
    {
        var room = CreateRoom(minGroupSize: 2, maxGroupSize: 4);
        room.Join(First, Start);

        var outcome = room.FormGroupAtDeadline(true, Start.AddMinutes(20));

        outcome.GroupFormed.Should().BeFalse();
        room.Waiters.Should().ContainSingle();
    }
}

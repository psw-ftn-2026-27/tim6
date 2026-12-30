using FluentAssertions;
using Shared.Domain.Exceptions;
using Social.Domain.Trips;
using Social.Domain.TripSchedules;
using Xunit;

namespace Social.Tests.Unit.TripSchedules;

public class TripScheduleTests
{
    private const int FirstDay = 10;
    private const int LastDay = 14;
    private static readonly TripPeriod Period = new(InMay(FirstDay), InMay(LastDay));
    private static readonly TimeOnly Morning = new(9, 0);
    private static readonly TimeOnly Evening = new(19, 30);

    private readonly Guid _proposalId = Guid.NewGuid();

    [Theory]
    [InlineData(FirstDay)]
    [InlineData(LastDay)]
    public void Activity_can_be_scheduled_for_the_first_and_the_last_day(int day)
    {
        var schedule = new TripSchedule(Guid.NewGuid());

        schedule.Schedule(_proposalId, new ActivityStart(InMay(day), Morning), Period);

        schedule.Activities.Should().Equal(new ScheduledActivity(_proposalId, new ActivityStart(InMay(day), Morning)));
    }

    [Theory]
    [InlineData(FirstDay - 1)]
    [InlineData(LastDay + 1)]
    public void Activity_cannot_be_scheduled_outside_the_trip(int day)
    {
        var schedule = new TripSchedule(Guid.NewGuid());

        var scheduling = () => schedule.Schedule(_proposalId, new ActivityStart(InMay(day), Morning), Period);

        scheduling.Should().Throw<DomainException>();
        schedule.Activities.Should().BeEmpty();
    }

    [Theory]
    [InlineData(FirstDay)]
    [InlineData(LastDay)]
    public void Activity_can_be_moved_to_the_first_and_the_last_day(int day)
    {
        var schedule = CreateScheduleWithActivityOn(12);

        schedule.Move(_proposalId, new ActivityStart(InMay(day), Evening), Period);

        schedule.Activities.Should().Equal(new ScheduledActivity(_proposalId, new ActivityStart(InMay(day), Evening)));
    }

    [Theory]
    [InlineData(FirstDay - 1)]
    [InlineData(LastDay + 1)]
    public void Activity_cannot_be_moved_outside_the_trip_and_stays_in_place(int day)
    {
        var schedule = CreateScheduleWithActivityOn(12);

        var moving = () => schedule.Move(_proposalId, new ActivityStart(InMay(day), Evening), Period);

        moving.Should().Throw<DomainException>();
        schedule.Activities.Should().Equal(new ScheduledActivity(_proposalId, new ActivityStart(InMay(12), Morning)));
    }

    [Fact]
    public void Proposal_already_in_the_schedule_cannot_be_scheduled_again()
    {
        var schedule = CreateScheduleWithActivityOn(12);

        var scheduling = () => schedule.Schedule(_proposalId, new ActivityStart(InMay(13), Evening), Period);

        scheduling.Should().Throw<DomainException>();
        schedule.Activities.Should().Equal(new ScheduledActivity(_proposalId, new ActivityStart(InMay(12), Morning)));
    }

    [Fact]
    public void Activity_cannot_be_scheduled_for_the_day_and_time_at_which_another_one_starts()
    {
        var schedule = CreateScheduleWithActivityOn(12);

        var scheduling = () => schedule.Schedule(Guid.NewGuid(), new ActivityStart(InMay(12), Morning), Period);

        scheduling.Should().Throw<DomainException>();
        schedule.Activities.Should().Equal(new ScheduledActivity(_proposalId, new ActivityStart(InMay(12), Morning)));
    }

    [Fact]
    public void Activities_can_share_the_day_or_the_start_time()
    {
        var sameDay = new ScheduledActivity(Guid.NewGuid(), new ActivityStart(InMay(12), Evening));
        var sameTime = new ScheduledActivity(Guid.NewGuid(), new ActivityStart(InMay(13), Morning));
        var schedule = CreateScheduleWithActivityOn(12);

        schedule.Schedule(sameDay.ProposalId, sameDay.Start, Period);
        schedule.Schedule(sameTime.ProposalId, sameTime.Start, Period);

        schedule.Activities.Should().Equal(
            new ScheduledActivity(_proposalId, new ActivityStart(InMay(12), Morning)), sameDay, sameTime);
    }

    [Fact]
    public void Activity_cannot_be_moved_to_the_day_and_time_at_which_another_one_starts_and_stays_in_place()
    {
        var other = new ScheduledActivity(Guid.NewGuid(), new ActivityStart(InMay(13), Evening));
        var schedule = CreateScheduleWithActivityOn(12);
        schedule.Schedule(other.ProposalId, other.Start, Period);

        var moving = () => schedule.Move(_proposalId, new ActivityStart(InMay(13), Evening), Period);

        moving.Should().Throw<DomainException>();
        schedule.Activities.Should().Equal(new ScheduledActivity(_proposalId, new ActivityStart(InMay(12), Morning)), other);
    }

    [Fact]
    public void Activity_can_be_saved_with_the_day_and_time_it_already_has()
    {
        var schedule = CreateScheduleWithActivityOn(12);

        schedule.Move(_proposalId, new ActivityStart(InMay(12), Morning), Period);

        schedule.Activities.Should().Equal(new ScheduledActivity(_proposalId, new ActivityStart(InMay(12), Morning)));
    }

    [Fact]
    public void New_period_removes_only_the_activities_outside_it()
    {
        var onNewFirstDay = Guid.NewGuid();
        var onNewLastDay = Guid.NewGuid();
        var schedule = new TripSchedule(Guid.NewGuid());
        schedule.Schedule(Guid.NewGuid(), new ActivityStart(InMay(10), Morning), Period);
        schedule.Schedule(onNewFirstDay, new ActivityStart(InMay(11), Morning), Period);
        schedule.Schedule(onNewLastDay, new ActivityStart(InMay(13), Morning), Period);
        schedule.Schedule(Guid.NewGuid(), new ActivityStart(InMay(14), Morning), Period);

        schedule.RemoveOutside(new TripPeriod(InMay(11), InMay(13)));

        schedule.Activities.Select(activity => activity.ProposalId).Should().Equal(onNewFirstDay, onNewLastDay);
    }

    private TripSchedule CreateScheduleWithActivityOn(int day)
    {
        var schedule = new TripSchedule(Guid.NewGuid());
        schedule.Schedule(_proposalId, new ActivityStart(InMay(day), Morning), Period);
        return schedule;
    }

    private static DateOnly InMay(int day) => new(2031, 5, day);
}

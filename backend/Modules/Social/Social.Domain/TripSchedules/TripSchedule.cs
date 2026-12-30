using Shared.Domain;
using Shared.Domain.Exceptions;
using Social.Domain.Trips;

namespace Social.Domain.TripSchedules;

// The period belongs to the trip, so it is passed in wherever a day has to be within it (P3, P7).
public sealed class TripSchedule : AggregateRoot
{
    public Guid TripId { get; private set; }
    private readonly List<ScheduledActivity> _activities = [];
    public IReadOnlyList<ScheduledActivity> Activities => _activities;

    private TripSchedule() { }

    public TripSchedule(Guid tripId) : base(Guid.NewGuid())
    {
        TripId = tripId;
    }

    public void Schedule(Guid proposalId, DateOnly date, TimeOnly startTime, TripPeriod period)
    {
        EnsureWithin(period, date);
        if (_activities.Any(activity => activity.ProposalId == proposalId))
        {
            throw new DomainException("This proposal is already in the schedule.");
        }
        EnsureStartIsFree(proposalId, date, startTime);

        _activities.Add(new ScheduledActivity(proposalId, date, startTime));
    }

    public void Move(Guid proposalId, DateOnly date, TimeOnly startTime, TripPeriod period)
    {
        EnsureWithin(period, date);
        EnsureStartIsFree(proposalId, date, startTime);
        Remove(proposalId);
        _activities.Add(new ScheduledActivity(proposalId, date, startTime));
    }

    public void Remove(Guid proposalId)
    {
        if (_activities.RemoveAll(activity => activity.ProposalId == proposalId) == 0)
        {
            throw new DomainException("This proposal is not in the schedule.");
        }
    }

    public void RemoveOutside(TripPeriod period)
    {
        _activities.RemoveAll(activity => !IsWithin(period, activity.Date));
    }

    // Two activities cannot start on the same day at the same time (P10). The activity itself is skipped,
    // so moving it to the start it already has is allowed.
    private void EnsureStartIsFree(Guid proposalId, DateOnly date, TimeOnly startTime)
    {
        if (_activities.Any(activity =>
            activity.ProposalId != proposalId && activity.Date == date && activity.StartTime == startTime))
        {
            throw new DomainException("Another activity already starts on this day at this time. Choose a different day or time.");
        }
    }

    private static void EnsureWithin(TripPeriod period, DateOnly date)
    {
        if (!IsWithin(period, date))
        {
            throw new DomainException("An activity can be scheduled only for a day of the trip.");
        }
    }

    // Both the start date and the end date belong to the trip.
    private static bool IsWithin(TripPeriod period, DateOnly date)
    {
        return date >= period.StartDate && date <= period.EndDate;
    }
}

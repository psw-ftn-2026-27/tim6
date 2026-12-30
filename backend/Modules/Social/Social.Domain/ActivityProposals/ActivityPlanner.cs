using Shared.Domain.Exceptions;
using Social.Domain.Trips;
using Social.Domain.TripSchedules;

namespace Social.Domain.ActivityProposals;

// Only a member of a trip that has not ended can propose activities, vote, and change the schedule. The rule
// spans the trip, its proposals, and its schedule, so it does not fit into any of these aggregates alone.
public sealed class ActivityPlanner
{
    public ActivityProposal ProposeTour(
        Trip trip,
        Guid userId,
        Guid tourId,
        ActivityProposal? existingProposal,
        DateOnly today)
    {
        trip.EnsureCanPlan(userId, today);
        if (existingProposal is not null)
        {
            throw new DomainException("This tour has already been proposed for the trip.");
        }

        return new ActivityProposal(trip.Id, userId, tourId);
    }

    public ActivityProposal ProposeLocation(Trip trip, Guid userId, ProposedLocation location, DateOnly today)
    {
        trip.EnsureCanPlan(userId, today);

        return new ActivityProposal(trip.Id, userId, location);
    }

    public void Vote(Trip trip, ActivityProposal proposal, Guid userId, DateOnly today)
    {
        trip.EnsureCanPlan(userId, today);

        proposal.Vote(userId);
    }

    public void WithdrawVote(Trip trip, ActivityProposal proposal, Guid userId, DateOnly today)
    {
        trip.EnsureCanPlan(userId, today);

        proposal.WithdrawVote(userId);
    }

    public void Schedule(
        Trip trip,
        TripSchedule schedule,
        ActivityProposal proposal,
        Guid userId,
        DateOnly date,
        TimeOnly startTime,
        DateOnly today)
    {
        trip.EnsureCanPlan(userId, today);
        if (proposal.TripId != trip.Id)
        {
            throw new DomainException("Only a proposal of this trip can be scheduled.");
        }

        schedule.Schedule(proposal.Id, date, startTime, trip.Period);
    }

    public void Move(
        Trip trip,
        TripSchedule schedule,
        Guid proposalId,
        Guid userId,
        DateOnly date,
        TimeOnly startTime,
        DateOnly today)
    {
        trip.EnsureCanPlan(userId, today);

        schedule.Move(proposalId, date, startTime, trip.Period);
    }

    public void Remove(Trip trip, TripSchedule schedule, Guid proposalId, Guid userId, DateOnly today)
    {
        trip.EnsureCanPlan(userId, today);

        schedule.Remove(proposalId);
    }
}

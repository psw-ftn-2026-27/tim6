using Shared.Domain.Exceptions;
using Social.Domain.Trips;

namespace Social.Domain.ActivityProposals;

// Only a member of a trip that has not ended can propose activities and vote (P1). The rule spans the
// trip and its proposals, so it does not fit into either aggregate alone.
public sealed class ActivityPlanner
{
    // A tour is available at the destination when it starts at most this far from it (P3).
    public const double TourSearchRadiusInKilometers = 30;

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
}

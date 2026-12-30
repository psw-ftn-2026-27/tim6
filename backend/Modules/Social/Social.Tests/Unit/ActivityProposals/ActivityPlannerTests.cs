using FluentAssertions;
using Shared.Domain.Exceptions;
using Social.Domain.ActivityProposals;
using Social.Domain.Trips;
using Social.Domain.TripSchedules;
using Xunit;

namespace Social.Tests.Unit.ActivityProposals;

public class ActivityPlannerTests
{
    private static readonly DateOnly Today = new(2031, 5, 1);

    private readonly Guid _memberId = Guid.NewGuid();
    private readonly Guid _tourId = Guid.NewGuid();
    private readonly ActivityPlanner _planner = new();

    [Fact]
    public void Tour_already_proposed_for_the_trip_cannot_be_proposed_again()
    {
        var trip = CreateTrip();
        var existingProposal = new ActivityProposal(trip.Id, _memberId, _tourId);

        var proposing = () => _planner.ProposeTour(trip, _memberId, _tourId, existingProposal, Today);

        proposing.Should().Throw<DomainException>();
    }

    [Fact]
    public void Proposal_of_another_trip_cannot_be_scheduled()
    {
        var trip = CreateTrip();
        var schedule = new TripSchedule(trip.Id);
        var otherTripsProposal = new ActivityProposal(Guid.NewGuid(), _memberId, _tourId);

        var scheduling = () => _planner.Schedule(
            trip, schedule, otherTripsProposal, _memberId, new ActivityStart(Today, new TimeOnly(10, 0)), Today);

        scheduling.Should().Throw<DomainException>();
        schedule.Activities.Should().BeEmpty();
    }

    private Trip CreateTrip()
    {
        var period = new TripPeriod(Today, Today.AddDays(3));
        return new Trip(_memberId, "Prolećni Prag", new Destination("Prag", 50.0755, 14.4378), period, Today);
    }
}

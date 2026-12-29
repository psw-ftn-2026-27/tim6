using Shared.Domain.Exceptions;

namespace Social.Domain.Trips;

// Both the start date and the end date belong to the trip (P1, P3).
public sealed record TripPeriod
{
    public DateOnly StartDate { get; private init; }
    public DateOnly EndDate { get; private init; }

    private TripPeriod() { }

    public TripPeriod(DateOnly startDate, DateOnly endDate)
    {
        if (endDate < startDate)
        {
            throw new DomainException("A trip cannot end before it starts.");
        }

        StartDate = startDate;
        EndDate = endDate;
    }
}

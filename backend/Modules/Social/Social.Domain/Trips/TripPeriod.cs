using Shared.Domain.Exceptions;

namespace Social.Domain.Trips;

// Both the start date and the end date belong to the trip (P1, P3), so both count towards its length (P12).
public sealed record TripPeriod
{
    private const int MaxDays = 30;

    public DateOnly StartDate { get; private init; }
    public DateOnly EndDate { get; private init; }

    private TripPeriod() { }

    public TripPeriod(DateOnly startDate, DateOnly endDate)
    {
        if (endDate < startDate)
        {
            throw new DomainException("A trip cannot end before it starts.");
        }
        if (endDate.DayNumber - startDate.DayNumber + 1 > MaxDays)
        {
            throw new DomainException($"A trip can last at most {MaxDays} days.");
        }

        StartDate = startDate;
        EndDate = endDate;
    }
}

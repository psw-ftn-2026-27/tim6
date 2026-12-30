namespace Social.Domain.TripSchedules;

// The day and the time always go together: two activities cannot have the same start (P10).
public sealed record ActivityStart
{
    public DateOnly Date { get; private init; }
    public TimeOnly Time { get; private init; }

    private ActivityStart() { }

    public ActivityStart(DateOnly date, TimeOnly time)
    {
        Date = date;
        Time = time;
    }
}

namespace Exploration.Domain.TourExecutions;

public sealed record ActivePeriod
{
    public DateTime Start { get; private init; }
    public DateTime? End { get; private init; }

    private ActivePeriod() { }

    public ActivePeriod(DateTime start, DateTime? end)
    {
        Start = start;
        End = end;
    }
}

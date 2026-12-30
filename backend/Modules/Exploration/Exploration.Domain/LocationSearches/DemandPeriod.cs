using Shared.Domain.Exceptions;

namespace Exploration.Domain.LocationSearches;

public sealed record DemandPeriod
{
    private const int DaysInWeek = 7;
    private const int MaxYears = 1;

    public DateOnly From { get; }
    public DateOnly To { get; }

    public DateTime StartsAt => From.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);
    public DateTime EndsBefore => To.AddDays(1).ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);

    public DemandPeriod(DateOnly from, DateOnly to)
    {
        if (from > to)
        {
            throw new DomainException("A period cannot start after it ends.");
        }
        if (to > from.AddYears(MaxYears))
        {
            throw new DomainException("A period cannot be longer than one year.");
        }

        From = from;
        To = to;
    }

    public bool Contains(DateTime moment)
    {
        return moment >= StartsAt && moment < EndsBefore;
    }

    public List<DateOnly> Weeks()
    {
        var daysSinceMonday = ((int)From.DayOfWeek + DaysInWeek - (int)DayOfWeek.Monday) % DaysInWeek;
        var weeks = new List<DateOnly>();
        for (var monday = From.AddDays(-daysSinceMonday); monday <= To; monday = monday.AddDays(DaysInWeek))
        {
            weeks.Add(monday);
        }

        return weeks;
    }
}

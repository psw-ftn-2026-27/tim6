using Shared.Domain.Exceptions;

namespace Payment.Domain.Discounts;

public sealed record DiscountPeriod
{
    public const int MaxLengthInDays = 14;

    public DateOnly Start { get; private init; }
    public DateOnly End { get; private init; }

    private DiscountPeriod() { }

    // Both the start day and the end day belong to the period.
    public DiscountPeriod(DateOnly start, DateOnly end)
    {
        if (end < start)
        {
            throw new DomainException("A discount cannot end before it starts.");
        }

        var lengthInDays = end.DayNumber - start.DayNumber + 1;
        if (lengthInDays > MaxLengthInDays)
        {
            throw new DomainException($"A discount lasts at most {MaxLengthInDays} days.");
        }

        Start = start;
        End = end;
    }

    // Counts started days, so both the start day and the end day are included.
    public int LengthInDays => End.DayNumber - Start.DayNumber + 1;

    public DiscountPeriod Preceding()
    {
        return new DiscountPeriod(Start.AddDays(-LengthInDays), Start.AddDays(-1));
    }

    public bool OverlapsWith(DiscountPeriod other)
    {
        return Start <= other.End && other.Start <= End;
    }
}

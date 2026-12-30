namespace Social.Domain.TripSchedules;

public sealed record ScheduledActivity
{
    public Guid ProposalId { get; private init; }
    public DateOnly Date { get; private init; }
    public TimeOnly StartTime { get; private init; }

    private ScheduledActivity() { }

    public ScheduledActivity(Guid proposalId, DateOnly date, TimeOnly startTime)
    {
        ProposalId = proposalId;
        Date = date;
        StartTime = startTime;
    }
}

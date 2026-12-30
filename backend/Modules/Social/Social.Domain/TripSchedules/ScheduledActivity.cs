namespace Social.Domain.TripSchedules;

public sealed record ScheduledActivity
{
    public Guid ProposalId { get; private init; }
    public ActivityStart Start { get; private init; }

    private ScheduledActivity()
    {
        Start = null!;
    }

    public ScheduledActivity(Guid proposalId, ActivityStart start)
    {
        ProposalId = proposalId;
        Start = start;
    }
}

namespace Games.Domain.GamePlans;

// One challenge of a plan and its place in the order the plan is played.
public sealed record PlanStep
{
    public Guid ChallengeId { get; private init; }
    public int Position { get; private init; }

    private PlanStep() { }

    public PlanStep(Guid challengeId, int position)
    {
        ChallengeId = challengeId;
        Position = position;
    }
}

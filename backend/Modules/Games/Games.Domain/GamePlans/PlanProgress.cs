namespace Games.Domain.GamePlans;

// How far the explorer got in a plan: its published steps in order, how many of them are solved
// and the challenge to play next, which is missing when none is left.
public sealed record PlanProgress(
    IReadOnlyList<PlanStepProgress> Steps,
    int SolvedCount,
    int TotalCount,
    Guid? NextChallengeId);

public sealed record PlanStepProgress(Guid ChallengeId, bool IsSolved);

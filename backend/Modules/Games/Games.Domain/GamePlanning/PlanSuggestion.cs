namespace Games.Domain.GamePlanning;

// The suggested challenges in the order they are played, and how long the plan takes.
public sealed record PlanSuggestion(
    IReadOnlyList<PlanCandidate> Challenges,
    int WalkingMinutes,
    int ChallengeMinutes,
    PlanOutcome Outcome);

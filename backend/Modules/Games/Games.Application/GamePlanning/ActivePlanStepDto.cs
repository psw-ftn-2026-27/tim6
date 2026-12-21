using Games.Application.Challenges;

namespace Games.Application.GamePlanning;

public sealed record ActivePlanStepDto(
    Guid ChallengeId,
    ChallengeKind Kind,
    string Name,
    LocationDto Location,
    bool IsSolved);

using Games.Application.Challenges;

namespace Games.Application.GamePlanning;

public sealed record ActivePlanDto(
    Guid Id,
    LocationDto Start,
    LocationDto End,
    DateTime Deadline,
    List<ActivePlanStepDto> Steps,
    int SolvedCount,
    int TotalCount,
    Guid? NextChallengeId);

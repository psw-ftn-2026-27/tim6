using Games.Application.Challenges;
using Games.Domain.Challenges;

namespace Games.Application.GamePlanning;

public sealed record ChallengeForPlanDto(
    Guid Id,
    ChallengeKind Kind,
    string Name,
    LocationDto Location,
    ChallengeTheme Theme,
    int DurationInMinutes,
    bool IsSolved);

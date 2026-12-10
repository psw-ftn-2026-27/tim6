using Games.Application.Challenges;
using Games.Domain.Challenges;

namespace Games.Application.GamePlanning;

public sealed record PlannedChallengeDto(
    Guid Id,
    ChallengeKind Kind,
    string Name,
    ChallengeTheme Theme,
    int DurationInMinutes,
    LocationDto Location);

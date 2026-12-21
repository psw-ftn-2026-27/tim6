using Games.Domain.Challenges;

namespace Games.Application.GroupHuntAuthoring;

public sealed record GroupHuntSummaryDto(
    Guid Id,
    string Name,
    string Description,
    ChallengeStatus Status,
    int MinGroupSize,
    int MaxGroupSize,
    int Xp,
    int StationCount,
    DateTime CreatedAt);

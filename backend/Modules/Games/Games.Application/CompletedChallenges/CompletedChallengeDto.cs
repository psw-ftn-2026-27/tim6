using Games.Application.Challenges;

namespace Games.Application.CompletedChallenges;

public sealed record CompletedChallengeDto(
    Guid TouristId,
    Guid ChallengeId,
    string Name,
    ChallengeKind Kind,
    int EarnedXp,
    DateTime SolvedAt);

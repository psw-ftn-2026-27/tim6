using Games.Domain.Challenges;

namespace Games.Application.StoryAuthoring;

// Episodes are ordered by their number. AvailableCoins is what all published challenges bring
// together; comparing it with TotalPrice is only information (P8).
public sealed record StoryDto(
    Guid Id,
    string Name,
    int Xp,
    int ReleaseGapInDays,
    string? FinalText,
    ChallengeStatus Status,
    DateTime? FirstPublishedAt,
    List<EpisodeDto> Episodes,
    List<string> MissingForPublishing,
    int TotalPrice,
    int AvailableCoins);

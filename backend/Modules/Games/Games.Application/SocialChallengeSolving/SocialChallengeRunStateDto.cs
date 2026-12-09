using Games.Application.Challenges;
using Games.Application.ExplorerExperiences;

namespace Games.Application.SocialChallengeSolving;

// EarnedXp and ExitMessage are set only for a tourist who solved the challenge, and XpAward only
// when the challenge was solved after levels were introduced.
public sealed record SocialChallengeRunStateDto(
    Guid Id,
    string Name,
    LocationDto? Location,
    int RangeInMeters,
    SolvingStatus Status,
    int ActiveCount,
    int RequiredPeople,
    int? EarnedXp,
    string? ExitMessage,
    XpAwardDto? XpAward);

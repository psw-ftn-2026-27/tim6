using Games.Domain.Challenges;

namespace Games.Application.Challenges;

public sealed record ThemeAndDurationDto(ChallengeTheme Theme, int DurationInMinutes);

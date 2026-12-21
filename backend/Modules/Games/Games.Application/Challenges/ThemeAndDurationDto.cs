using Games.Domain.Challenges;

namespace Games.Application.Challenges;

public sealed record ThemeAndDurationDto(ChallengeTheme Theme, int DurationInMinutes)
{
    // Null for a challenge created before themes and durations existed.
    public static ThemeAndDurationDto? From(ThemeAndDuration? themeAndDuration)
    {
        return themeAndDuration is null
            ? null
            : new ThemeAndDurationDto(themeAndDuration.Theme, themeAndDuration.DurationInMinutes);
    }
}

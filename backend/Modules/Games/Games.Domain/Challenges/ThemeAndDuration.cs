using Shared.Domain.Exceptions;

namespace Games.Domain.Challenges;

// What a challenge is about and how long it takes, so that it reaches explorers who match it.
public sealed record ThemeAndDuration
{
    private const int MinDurationInMinutes = 1;
    private const int MaxDurationInMinutes = 180;

    public ChallengeTheme Theme { get; private init; }
    public int DurationInMinutes { get; private init; }

    private ThemeAndDuration() { }

    public ThemeAndDuration(ChallengeTheme theme, int durationInMinutes)
    {
        if (!Enum.IsDefined(theme))
        {
            throw new DomainException("A challenge theme is action, calm, food or sights.");
        }
        if (durationInMinutes < MinDurationInMinutes || durationInMinutes > MaxDurationInMinutes)
        {
            throw new DomainException(
                $"A challenge lasts between {MinDurationInMinutes} and {MaxDurationInMinutes} minutes.");
        }

        Theme = theme;
        DurationInMinutes = durationInMinutes;
    }
}

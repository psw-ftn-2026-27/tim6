using Shared.Domain.Exceptions;

namespace Games.Domain.Challenges;

// A challenge that an explorer's plan can hold, so it has a theme and a duration: a quiz and a
// location challenge. A social challenge depends on other people and a time slot, so it has neither.
public abstract class ThemedChallenge : Challenge
{
    // Null only for a challenge created before themes and durations existed.
    public ThemeAndDuration? ThemeAndDuration { get; protected set; }

    protected ThemedChallenge() { }

    protected ThemedChallenge(Guid id)
        : base(id) { }

    // Unlike the rest of the content, the theme and duration change after publishing too (P4).
    public void SetThemeAndDuration(ThemeAndDuration themeAndDuration)
    {
        EnsureNotArchived();
        EnsureThemeAndDuration(themeAndDuration);

        ThemeAndDuration = themeAndDuration;
    }

    protected static void EnsureThemeAndDuration(ThemeAndDuration themeAndDuration)
    {
        if (themeAndDuration is null)
        {
            throw new DomainException("A challenge requires a theme and a duration.");
        }
    }

    // An archived challenge never returns to play, so its content no longer changes.
    private void EnsureNotArchived()
    {
        if (Status == ChallengeStatus.Archived)
        {
            throw new DomainException($"An archived {KindName} cannot be changed.");
        }
    }
}

using Games.Domain.Challenges;
using Shared.Domain.Exceptions;

namespace Games.Domain.GamePlanning;

// What an explorer asks a plan for: where to start and end, how long they have and what interests them.
public sealed record PlanRequest
{
    private const int MinAvailableMinutes = 15;
    private const int MaxAvailableMinutes = 480;

    public Location Start { get; }
    public Location End { get; }
    public int AvailableMinutes { get; }
    public IReadOnlyList<ChallengeTheme> Themes { get; }

    public PlanRequest(Location start, Location end, int availableMinutes, List<ChallengeTheme> themes)
    {
        if (availableMinutes < MinAvailableMinutes || availableMinutes > MaxAvailableMinutes)
        {
            throw new DomainException(
                $"A plan takes between {MinAvailableMinutes} and {MaxAvailableMinutes} minutes.");
        }
        if (themes is null || themes.Count == 0)
        {
            throw new DomainException("A plan requires at least one theme.");
        }

        Start = start;
        End = end;
        AvailableMinutes = availableMinutes;
        Themes = [.. themes];
    }
}

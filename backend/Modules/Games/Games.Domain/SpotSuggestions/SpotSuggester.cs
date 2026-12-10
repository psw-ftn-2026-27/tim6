using Games.Domain.Challenges;
using Games.Domain.ExplorerExperiences;
using Shared.Domain.Exceptions;

namespace Games.Domain.SpotSuggestions;

// The level, the explorer's presence, the number of pending suggestions and the duplicates all
// need data beyond one suggestion, so the rules for suggesting a spot live here (P1 to P4).
public sealed class SpotSuggester
{
    public const int RequiredLevel = 10;
    public const int MaxPending = 3;
    public const double MaxDistanceFromSpotInMeters = 50;

    public SpotSuggestion Suggest(ExplorerLevel level, Location position,
        IReadOnlyCollection<SpotSuggestion> authorSuggestions, IReadOnlyCollection<SpotSuggestion> nearbySuggestions,
        Guid authorId, string name, string description, SpotCategory category, Location location,
        List<string> photos, List<Clue> clues)
    {
        if (level.Number < RequiredLevel)
        {
            throw new DomainException($"You need to reach level {RequiredLevel} to suggest hidden spots.");
        }
        if (position.DistanceTo(location) > MaxDistanceFromSpotInMeters)
        {
            throw new DomainException($"You must be within {MaxDistanceFromSpotInMeters} m of the spot you suggest.");
        }
        if (authorSuggestions.Count(suggestion => suggestion.IsPending()) >= MaxPending)
        {
            throw new DomainException($"You can have at most {MaxPending} pending spot suggestions.");
        }
        // The message does not describe the existing spot, so a hidden spot is not revealed.
        if (nearbySuggestions.Any(suggestion => suggestion.BlocksLocation(location)))
        {
            throw new DomainException("A suggested or approved spot already exists here.");
        }

        return new SpotSuggestion(authorId, name, description, category, location, photos, clues);
    }
}

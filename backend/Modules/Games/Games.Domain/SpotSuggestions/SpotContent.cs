using Games.Domain.Challenges;
using Shared.Domain.Exceptions;

namespace Games.Domain.SpotSuggestions;

// What an explorer writes about a suggested spot. It checks its own composition (P5), so a
// suggestion is created and edited only with valid content.
public sealed record SpotContent
{
    public const int MinPhotos = 1;
    public const int MaxPhotos = 3;
    public const int MaxClues = 6;

    public string Name { get; }
    public string Description { get; }
    public SpotCategory Category { get; }
    public IReadOnlyList<string> Photos { get; }
    public IReadOnlyList<Clue> Clues { get; }

    public SpotContent(string name, string description, SpotCategory category, List<string> photos, List<Clue> clues)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new DomainException("A spot suggestion requires a name.");
        }
        if (string.IsNullOrWhiteSpace(description))
        {
            throw new DomainException("A spot suggestion requires a description.");
        }
        if (!Enum.IsDefined(category))
        {
            throw new DomainException("A spot suggestion requires a known category.");
        }
        if (photos.Count < MinPhotos || photos.Count > MaxPhotos)
        {
            throw new DomainException($"A spot suggestion has {MinPhotos} to {MaxPhotos} photos.");
        }
        if (photos.Any(string.IsNullOrWhiteSpace))
        {
            throw new DomainException("Every photo of a spot suggestion requires an image.");
        }
        // Clues are optional, because the administrator adds them when the spot becomes a stop of a hunt.
        if (clues.Count > MaxClues)
        {
            throw new DomainException($"A spot suggestion has at most {MaxClues} clues.");
        }

        Name = name;
        Description = description;
        Category = category;
        Photos = [.. photos];
        Clues = [.. clues];
    }
}

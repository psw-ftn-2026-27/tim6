using Shared.Domain.Exceptions;

namespace Games.Domain.Challenges;

// One clue that leads to a hidden spot: either a short text or a photo, never both. A spot
// suggestion and a station of a group hunt both hold clues.
public sealed record Clue
{
    public string? Text { get; private init; }
    public string? Photo { get; private init; }

    private Clue() { }

    public Clue(string? text, string? photo)
    {
        var hasText = !string.IsNullOrWhiteSpace(text);
        var hasPhoto = !string.IsNullOrWhiteSpace(photo);
        if (hasText == hasPhoto)
        {
            throw new DomainException("A clue is either a text or a photo.");
        }

        Text = hasText ? text : null;
        Photo = hasPhoto ? photo : null;
    }
}

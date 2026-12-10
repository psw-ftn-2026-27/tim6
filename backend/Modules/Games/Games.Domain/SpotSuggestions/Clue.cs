using Shared.Domain.Exceptions;

namespace Games.Domain.SpotSuggestions;

// One clue that leads to a suggested spot: either a short text or a photo, never both (P5).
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

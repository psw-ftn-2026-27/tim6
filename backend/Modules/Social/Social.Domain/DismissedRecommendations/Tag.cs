namespace Social.Domain.DismissedRecommendations;

/// <summary>
/// A tour tag as <see cref="CompanionRecommender"/> compares it: the text without leading and trailing spaces,
/// equal to another tag regardless of letter case.
/// </summary>
public sealed record Tag
{
    public string Text { get; }

    public Tag(string text)
    {
        Text = text.Trim();
    }

    public bool Equals(Tag? other)
    {
        return other is not null && string.Equals(Text, other.Text, StringComparison.OrdinalIgnoreCase);
    }

    public override int GetHashCode()
    {
        return StringComparer.OrdinalIgnoreCase.GetHashCode(Text);
    }
}

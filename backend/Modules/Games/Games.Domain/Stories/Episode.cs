using Shared.Domain;
using Shared.Domain.Exceptions;

namespace Games.Domain.Stories;

// One episode of a story. It changes only through its story, which also keeps its number.
public sealed class Episode : Entity
{
    private const int FirstNumber = 1;

    public int Number { get; private set; }
    public EpisodeContent Content { get; private set; }

    private bool IsFirst => Number == FirstNumber;

    private Episode()
    {
        Content = null!;
    }

    internal Episode(int number, EpisodeContent content)
        : base(Guid.NewGuid())
    {
        Number = number;
        Content = content;
        EnsureFirstIsFree(content);
    }

    internal void ReplaceContent(EpisodeContent content)
    {
        EnsureFirstIsFree(content);

        Content = content;
    }

    // An episode that becomes the first one loses its price, because the first one is free (P2).
    internal void Renumber(int number)
    {
        Number = number;
        if (IsFirst && Content.Price is not null)
        {
            Content = Content.WithoutPrice();
        }
    }

    // The names of the parts the episode still lacks before its story can be published (P1).
    public List<string> MissingParts()
    {
        var missing = new List<string>();
        if (Content.Title is null)
        {
            missing.Add("title");
        }
        if (Content.StoryPart is null)
        {
            missing.Add("story part");
        }
        if (Content.Location is null)
        {
            missing.Add("location");
        }
        if (Content.Question is null)
        {
            missing.Add("question");
        }
        if (!IsFirst && Content.Price is null)
        {
            missing.Add("price");
        }
        return missing;
    }

    private void EnsureFirstIsFree(EpisodeContent content)
    {
        if (IsFirst && content.Price is not null)
        {
            throw new DomainException("The first episode of a story is free, so it has no price.");
        }
    }
}

using Shared.Domain;
using Shared.Domain.Exceptions;

namespace Social.Domain.Stories;

public sealed class Story : AggregateRoot
{
    // A story is active for this long after it is published (P7).
    public static readonly TimeSpan ActiveDuration = TimeSpan.FromHours(24);

    public Guid AuthorId { get; private set; }
    public string Image { get; private set; }
    public DateTime PublishedAt { get; private set; }
    public bool IsHighlight { get; private set; }
    public StoryReference Reference { get; private set; }

    private Story()
    {
        Image = null!;
        Reference = null!;
    }

    public Story(Guid authorId, string image, StoryReference reference, DateTime publishedAt)
        : base(Guid.NewGuid())
    {
        if (string.IsNullOrWhiteSpace(image))
        {
            throw new DomainException("A story requires an image.");
        }
        if (reference is null)
        {
            throw new DomainException("A story requires a reference to a tour, a challenge or a blog.");
        }

        AuthorId = authorId;
        Image = image;
        Reference = reference;
        PublishedAt = publishedAt;
    }

    public void MarkAsHighlight(Guid userId)
    {
        EnsureAuthor(userId);

        IsHighlight = true;
    }

    public void RemoveHighlight(Guid userId)
    {
        EnsureAuthor(userId);

        IsHighlight = false;
    }

    public void EnsureCanBeDeletedBy(Guid userId)
    {
        EnsureAuthor(userId);
    }

    private void EnsureAuthor(Guid userId)
    {
        if (AuthorId != userId)
        {
            throw new DomainException("Only the author can change their story.");
        }
    }
}

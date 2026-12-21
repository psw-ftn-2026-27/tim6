using Shared.Domain;
using Shared.Domain.Exceptions;

namespace Social.Domain.TravelCollections;

/// <summary>
/// A published group of the author's highlights about one tour. The stories are not stored here:
/// they are the author's highlights that reference <see cref="TourId"/>.
/// </summary>
public sealed class TravelCollection : AggregateRoot
{
    public Guid AuthorId { get; private set; }
    public Guid TourId { get; private set; }
    public string Name { get; private set; }
    // Read-only from outside, so the tags change only through Edit and its checks.
    private readonly List<CollectionTag> _tags = [];
    public IReadOnlyList<CollectionTag> Tags => _tags;
    public CollectionStatus Status { get; private set; }

    private TravelCollection()
    {
        Name = null!;
    }

    public TravelCollection(Guid authorId, Guid tourId, CollectionContent content)
        : base(Guid.NewGuid())
    {
        AuthorId = authorId;
        TourId = tourId;
        Name = content.Name;
        _tags.AddRange(content.Tags);
        Status = CollectionStatus.Published;
    }

    public void Edit(Guid userId, CollectionContent content)
    {
        EnsureAuthor(userId);

        Name = content.Name;
        _tags.Clear();
        _tags.AddRange(content.Tags);
    }

    public void Unpublish(Guid userId)
    {
        EnsureAuthor(userId);

        Status = CollectionStatus.Withdrawn;
    }

    public void Republish(Guid userId)
    {
        EnsureAuthor(userId);

        Status = CollectionStatus.Published;
    }

    private void EnsureAuthor(Guid userId)
    {
        if (AuthorId != userId)
        {
            throw new DomainException("Only the author can change their travel collection.");
        }
    }
}

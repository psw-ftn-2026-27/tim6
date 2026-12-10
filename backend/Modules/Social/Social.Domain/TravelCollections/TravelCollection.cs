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
    public List<CollectionTag> Tags { get; private set; }
    public CollectionStatus Status { get; private set; }

    private TravelCollection()
    {
        Name = null!;
        Tags = null!;
    }

    public TravelCollection(Guid authorId, Guid tourId, string name, List<CollectionTag> tags)
        : base(Guid.NewGuid())
    {
        EnsureValidContent(name, tags);

        AuthorId = authorId;
        TourId = tourId;
        Name = name;
        Tags = [.. tags];
        Status = CollectionStatus.Published;
    }

    public void Edit(Guid userId, string name, List<CollectionTag> tags)
    {
        EnsureAuthor(userId);
        EnsureValidContent(name, tags);

        Name = name;
        Tags = [.. tags];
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

    private static void EnsureValidContent(string name, List<CollectionTag> tags)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new DomainException("A travel collection requires a name.");
        }
        if (tags is null)
        {
            throw new DomainException("A travel collection requires a list of tags, which may be empty.");
        }
        if (tags.Any(tag => !Enum.IsDefined(tag)))
        {
            throw new DomainException("A travel collection tag must be one of the offered tags.");
        }
    }

    private void EnsureAuthor(Guid userId)
    {
        if (AuthorId != userId)
        {
            throw new DomainException("Only the author can change their travel collection.");
        }
    }
}

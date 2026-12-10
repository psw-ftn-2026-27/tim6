using Shared.Domain.Exceptions;

namespace Social.Domain.TravelCollections;

// What the author writes about a collection: its name and its tags. Both are set together when the
// collection is published or edited, so they are checked together, here (P5, P13).
public sealed record CollectionContent
{
    public string Name { get; private init; }
    public IReadOnlyList<CollectionTag> Tags { get; private init; }

    public CollectionContent(string name, List<CollectionTag> tags)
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

        Name = name;
        Tags = [.. tags];
    }
}

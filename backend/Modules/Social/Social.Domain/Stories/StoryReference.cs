using Shared.Domain.Exceptions;

namespace Social.Domain.Stories;

public sealed record StoryReference
{
    public StoryReferenceType Type { get; private init; }
    public Guid ReferenceId { get; private init; }
    public string Name { get; private init; }

    private StoryReference()
    {
        Name = null!;
    }

    public StoryReference(StoryReferenceType type, Guid referenceId, string name)
    {
        if (referenceId == Guid.Empty)
        {
            throw new DomainException("A story reference requires the referenced content.");
        }
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new DomainException("A story reference requires the name of the referenced content.");
        }

        Type = type;
        ReferenceId = referenceId;
        Name = name;
    }
}

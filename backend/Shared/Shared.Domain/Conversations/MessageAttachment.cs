using Shared.Domain.Exceptions;

namespace Shared.Domain.Conversations;

public sealed record MessageAttachment
{
    public MessageAttachmentType Type { get; private init; }
    public Guid ReferenceId { get; private init; }

    private MessageAttachment() { }

    public MessageAttachment(MessageAttachmentType type, Guid referenceId)
    {
        if (referenceId == Guid.Empty)
        {
            throw new DomainException("A message attachment requires the attached content.");
        }

        Type = type;
        ReferenceId = referenceId;
    }
}

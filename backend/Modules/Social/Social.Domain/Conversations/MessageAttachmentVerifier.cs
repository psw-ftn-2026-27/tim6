using Shared.Domain.Conversations;
using Shared.Domain.Exceptions;
using Social.Domain.Blogs;

namespace Social.Domain.Conversations;

public sealed class MessageAttachmentVerifier
{
    public void EnsureSupportedType(MessageAttachmentType type)
    {
        if (!Enum.IsDefined(type))
        {
            throw new DomainException("Only a tour or a blog can be attached to a message.");
        }
    }

    public MessageAttachment AttachTour(Guid tourId, bool isPublished)
    {
        if (!isPublished)
        {
            throw new DomainException("Only a published tour can be attached to a message.");
        }

        return new MessageAttachment(MessageAttachmentType.Tour, tourId);
    }

    public MessageAttachment AttachBlog(Blog blog)
    {
        if (blog.Status != BlogStatus.Published)
        {
            throw new DomainException("Only a published blog can be attached to a message.");
        }

        return new MessageAttachment(MessageAttachmentType.Blog, blog.Id);
    }
}

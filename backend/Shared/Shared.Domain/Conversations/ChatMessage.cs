using Shared.Domain.Exceptions;

namespace Shared.Domain.Conversations;

public sealed class ChatMessage : AggregateRoot
{
    public Guid ConversationId { get; private set; }
    public Guid AuthorId { get; private set; }
    public MessageContent? Content { get; private set; }
    public MessageAttachment? Attachment { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? EditedAt { get; private set; }
    public DateTime? DeletedAt { get; private set; }
    public DateTime? ReadAt { get; private set; }
    public bool IsDeleted => DeletedAt is not null;

    private ChatMessage() { }

    internal ChatMessage(
        Guid conversationId,
        Guid authorId,
        MessageContent content,
        DateTime createdAt,
        MessageAttachment? attachment)
        : base(Guid.NewGuid())
    {
        ConversationId = conversationId;
        AuthorId = authorId;
        Content = content;
        CreatedAt = createdAt;
        Attachment = attachment;
    }

    public void Edit(Guid editorId, string content, DateTime editedAt)
    {
        if (editorId != AuthorId)
        {
            throw new DomainException("Only the author can edit a message.");
        }
        if (IsDeleted)
        {
            throw new DomainException("The message can no longer be edited.");
        }

        Content = new MessageContent(content);
        EditedAt = editedAt;
    }

    public void Delete(DateTime deletedAt)
    {
        if (IsDeleted)
        {
            throw new DomainException("A deleted message cannot be deleted again.");
        }

        Content = null;
        Attachment = null;
        DeletedAt = deletedAt;
    }

    /// <summary>
    /// Records only the first reading. Reading an own, deleted or already read message changes
    /// nothing, so the same conversation can be marked as read again at any time.
    /// </summary>
    public void MarkAsRead(Guid readerId, DateTime readAt)
    {
        if (readerId == AuthorId || IsDeleted || ReadAt is not null)
        {
            return;
        }

        ReadAt = readAt;
    }
}

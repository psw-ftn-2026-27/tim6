using Shared.Domain.Exceptions;

namespace Shared.Domain.Notifications;

public sealed class Notification : AggregateRoot
{
    public Guid RecipientId { get; private init; }
    public string Type { get; private set; } = string.Empty;
    public string Title { get; private set; } = string.Empty;
    public string Text { get; private set; } = string.Empty;
    public Guid? EntityId { get; private set; }
    public DateTime CreatedAt { get; private init; }
    public bool IsRead { get; private set; }

    private Notification()
    {
    }

    public Notification(Guid recipientId, string type, string title, string text, Guid? entityId)
        : base(Guid.NewGuid())
    {
        if (string.IsNullOrWhiteSpace(type) ||
            string.IsNullOrWhiteSpace(title) || 
            string.IsNullOrWhiteSpace(text))
            throw new DomainException("Notification type, title and text are required.");

        RecipientId = recipientId;
        Type = type;
        Title = title;
        Text = text;
        EntityId = entityId;
        CreatedAt = DateTime.UtcNow;
    }

    public void MarkAsRead(Guid userId)
    {
        EnsureRecipient(userId);
        if (IsRead) throw new DomainException("Notification has already been marked as read.");
        IsRead = true;
    }

    public void EnsureCanDelete(Guid userId) => EnsureRecipient(userId);

    private void EnsureRecipient(Guid userId)
    {
        if (RecipientId != userId) throw new NotFoundException("Notification doesn't exist.");
    }
}

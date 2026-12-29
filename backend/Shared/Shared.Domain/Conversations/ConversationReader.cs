using Shared.Domain.Exceptions;

namespace Shared.Domain.Conversations;

public sealed class ConversationReader
{
    public void MarkAsRead(
        Conversation conversation, Guid readerId, IReadOnlyList<ChatMessage> messages, DateTime readAt)
    {
        if (!conversation.CanBeReadBy(readerId))
        {
            throw new DomainException("The user does not participate in the conversation.");
        }

        if (messages.Any(message => message.ConversationId != conversation.Id))
        {
            throw new DomainException("The message does not belong to this conversation.");
        }

        foreach (var message in messages)
        {
            message.MarkAsRead(readerId, readAt);
        }
    }
}

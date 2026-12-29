using Shared.Domain.Conversations;
using Shared.Domain.Exceptions;

namespace Social.Domain.Conversations;

// Whether two users may message each other depends on follows, clubs and audiences, which the
// shared conversation does not know, so the rule does not fit into the conversation itself.
public sealed class DirectMessenger
{
    public ChatMessage Send(
        Conversation conversation,
        Guid senderId,
        string content,
        MessageAttachment? attachment,
        UserConnection connection,
        DateTime sentAt)
    {
        if (!connection.CanMessage)
        {
            throw new DomainException(
                "You are no longer connected with this user, so you cannot send new messages.");
        }

        return conversation.CreateMessage(senderId, content, sentAt, attachment);
    }

    public void Edit(
        ChatMessage message, Guid editorId, string content, UserConnection connection, DateTime editedAt)
    {
        if (!connection.CanMessage)
        {
            throw new DomainException("The message can no longer be edited.");
        }

        message.Edit(editorId, content, editedAt);
    }
}

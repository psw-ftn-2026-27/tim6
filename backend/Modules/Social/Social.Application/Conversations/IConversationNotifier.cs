namespace Social.Application.Conversations;

public interface IConversationNotifier
{
    Task MessageSentAsync(Guid conversationId);
    Task MessageDeletedAsync(Guid conversationId);
}

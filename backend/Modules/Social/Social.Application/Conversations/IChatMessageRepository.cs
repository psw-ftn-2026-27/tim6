using Shared.Domain.Conversations;

namespace Social.Application.Conversations;

public interface IChatMessageRepository
{
    Task<ChatMessage?> GetByIdAsync(Guid id);
    Task<List<ChatMessage>> GetByIdsAsync(List<Guid> ids);
    Task<List<ChatMessage>> GetUnreadFromOthersAsync(Guid conversationId, Guid readerId);
    void Add(ChatMessage message);
}

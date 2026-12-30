using Microsoft.EntityFrameworkCore;
using Shared.Domain.Conversations;
using Social.Application.Conversations;

namespace Social.Infrastructure.Persistence.Conversations;

internal sealed class ChatMessageRepository : IChatMessageRepository
{
    private readonly SocialDbContext _dbContext;
    public ChatMessageRepository(SocialDbContext dbContext) => _dbContext = dbContext;
    public Task<ChatMessage?> GetByIdAsync(Guid id) =>
        _dbContext.ChatMessages.FirstOrDefaultAsync(message => message.Id == id);
    public Task<List<ChatMessage>> GetByIdsAsync(List<Guid> ids) =>
        _dbContext.ChatMessages.Where(message => ids.Contains(message.Id)).ToListAsync();
    public Task<List<ChatMessage>> GetUnreadFromOthersAsync(Guid conversationId, Guid readerId) =>
        _dbContext.ChatMessages.Where(message =>
            message.ConversationId == conversationId && message.AuthorId != readerId &&
            message.ReadAt == null && message.DeletedAt == null).ToListAsync();
    public void Add(ChatMessage message) => _dbContext.ChatMessages.Add(message);
}

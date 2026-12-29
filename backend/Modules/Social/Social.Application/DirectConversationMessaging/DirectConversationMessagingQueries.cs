using Identity.Contracts;
using Shared.Domain;
using Shared.Domain.Conversations;
using Shared.Domain.Exceptions;
using Social.Application.Conversations;

namespace Social.Application.DirectConversationMessaging;

public sealed class DirectConversationMessagingQueries
{
    private readonly IConversationRepository _conversationRepository;
    private readonly IConversationReadRepository _readRepository;
    private readonly UserConnectionLoader _connectionLoader;
    private readonly AttachmentContentLoader _attachmentContentLoader;
    private readonly IIdentityApi _identityApi;

    public DirectConversationMessagingQueries(
        IConversationRepository conversationRepository,
        IConversationReadRepository readRepository,
        UserConnectionLoader connectionLoader,
        AttachmentContentLoader attachmentContentLoader,
        IIdentityApi identityApi)
    {
        _conversationRepository = conversationRepository;
        _readRepository = readRepository;
        _connectionLoader = connectionLoader;
        _attachmentContentLoader = attachmentContentLoader;
        _identityApi = identityApi;
    }

    public async Task<Social.Application.Conversations.UserSearchPageDto> SearchUsersAsync(
        Guid userId, string searchTerm, int page, int pageSize)
    {
        var result = await _identityApi.SearchUsersAsync(searchTerm, Math.Max(page, 1), Math.Clamp(pageSize, 1, 100));
        var connections = await _connectionLoader.LoadAsync(
            userId, result.Items.Select(user => user.UserId).ToList());
        return new Social.Application.Conversations.UserSearchPageDto(
            result.Items.Select(user => new ConversationUserDto(
                user.UserId, user.Email, connections[user.UserId].CanMessage)).ToList(),
            result.TotalCount);
    }

    public async Task<PageResult<ConversationSummaryDto>> GetMineAsync(
        Guid userId, int page, int pageSize)
    {
        var conversations = await _readRepository.GetMineAsync(
            userId, Math.Max(page, 1), Math.Clamp(pageSize, 1, 100));
        var users = await _identityApi.GetUsersByIdsAsync(
            conversations.Items.Select(conversation => conversation.OtherParticipantId));
        return new PageResult<ConversationSummaryDto>(conversations.Items.Select(conversation =>
            conversation with
            {
                OtherParticipantEmail = users.TryGetValue(conversation.OtherParticipantId, out var user)
                    ? user.Email : null
            }).ToList(), conversations.TotalCount);
    }

    public async Task<ConversationDto> GetConversationAsync(Guid userId, Guid conversationId)
    {
        await EnsureAccessAsync(userId, conversationId);
        var conversation = await _readRepository.GetAsync(conversationId)
            ?? throw new NotFoundException($"Conversation {conversationId} does not exist.");
        var users = await _identityApi.GetUsersByIdsAsync(
            conversation.Participants.Select(participant => participant.UserId));
        var otherParticipant = conversation.Participants.First(participant => participant.UserId != userId);
        var connection = await _connectionLoader.LoadAsync(userId, otherParticipant.UserId);
        return conversation with
        {
            CanMessage = connection.CanMessage,
            Participants = conversation.Participants.Select(participant => participant with
            {
                UserEmail = users.TryGetValue(participant.UserId, out var user) ? user.Email : null
            }).ToList()
        };
    }

    public async Task<MessagePageDto> GetMessagesAsync(
        Guid userId, Guid conversationId, MessageCursorDto? cursor, bool afterCursor, int pageSize)
    {
        await EnsureAccessAsync(userId, conversationId);
        var messages = await _readRepository.GetMessagesAsync(
            conversationId, cursor, afterCursor, Math.Clamp(pageSize, 1, 100));
        return messages with { Items = await _attachmentContentLoader.WithCardsAsync(messages.Items) };
    }

    public Task<PageResult<AttachmentOptionDto>> GetAttachmentOptionsAsync(
        MessageAttachmentType type, string? nameFragment, int page, int pageSize) =>
        _attachmentContentLoader.SearchPublishedAsync(
            type, (nameFragment ?? "").Trim(), Math.Max(page, 1), Math.Clamp(pageSize, 1, 100));

    public async Task EnsureAccessAsync(Guid userId, Guid conversationId)
    {
        var conversation = await _conversationRepository.GetByIdAsync(conversationId);
        if (conversation is null || !conversation.CanBeReadBy(userId))
        {
            throw new NotFoundException($"Conversation {conversationId} does not exist.");
        }
    }
}

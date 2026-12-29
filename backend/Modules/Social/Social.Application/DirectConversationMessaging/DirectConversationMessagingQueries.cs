using Exploration.Contracts;
using Identity.Contracts;
using Shared.Domain;
using Shared.Domain.Conversations;
using Shared.Domain.Exceptions;
using Social.Application.Blogs;
using Social.Application.Conversations;

namespace Social.Application.DirectConversationMessaging;

public sealed class DirectConversationMessagingQueries
{
    private readonly IConversationRepository _conversationRepository;
    private readonly IConversationReadRepository _readRepository;
    private readonly IBlogReadRepository _blogReadRepository;
    private readonly UserConnectionLoader _connectionLoader;
    private readonly IIdentityApi _identityApi;
    private readonly IExplorationApi _explorationApi;

    public DirectConversationMessagingQueries(
        IConversationRepository conversationRepository,
        IConversationReadRepository readRepository,
        IBlogReadRepository blogReadRepository,
        UserConnectionLoader connectionLoader,
        IIdentityApi identityApi,
        IExplorationApi explorationApi)
    {
        _conversationRepository = conversationRepository;
        _readRepository = readRepository;
        _blogReadRepository = blogReadRepository;
        _connectionLoader = connectionLoader;
        _identityApi = identityApi;
        _explorationApi = explorationApi;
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
        return messages with { Items = await WithAttachmentCardsAsync(messages.Items) };
    }

    public async Task<PageResult<AttachmentOptionDto>> GetAttachmentOptionsAsync(
        MessageAttachmentType type, string? nameFragment, int page, int pageSize)
    {
        var fragment = (nameFragment ?? "").Trim();
        page = Math.Max(page, 1);
        pageSize = Math.Clamp(pageSize, 1, 100);

        return type switch
        {
            MessageAttachmentType.Tour => await SearchPublishedToursAsync(fragment, page, pageSize),
            MessageAttachmentType.Blog =>
                await _blogReadRepository.SearchPublishedByTitleAsync(fragment, page, pageSize),
            _ => throw new ArgumentOutOfRangeException(nameof(type))
        };
    }

    public async Task EnsureAccessAsync(Guid userId, Guid conversationId)
    {
        var conversation = await _conversationRepository.GetByIdAsync(conversationId);
        if (conversation is null || !conversation.CanBeReadBy(userId))
        {
            throw new NotFoundException($"Conversation {conversationId} does not exist.");
        }
    }

    private async Task<PageResult<AttachmentOptionDto>> SearchPublishedToursAsync(
        string nameFragment, int page, int pageSize)
    {
        var found = await _explorationApi.SearchPublishedToursByNameAsync(nameFragment, page, pageSize);
        return new PageResult<AttachmentOptionDto>(
            found.Items.Select(tour => new AttachmentOptionDto(tour.TourId, tour.Name)).ToList(),
            found.TotalCount);
    }

    private async Task<List<ChatMessageDto>> WithAttachmentCardsAsync(List<ChatMessageDto> messages)
    {
        var attachments = messages.Select(message => message.Attachment).OfType<MessageAttachmentDto>().ToList();
        var tours = await GetPublishedTourCardsAsync(ReferenceIdsOf(attachments, MessageAttachmentType.Tour));
        var blogs = await GetPublishedBlogCardsAsync(ReferenceIdsOf(attachments, MessageAttachmentType.Blog));

        return messages.Select(message => message.Attachment is null
            ? message
            : message with
            {
                Attachment = (message.Attachment.Type == MessageAttachmentType.Tour ? tours : blogs)
                    .GetValueOrDefault(message.Attachment.ReferenceId, message.Attachment)
            }).ToList();
    }

    private async Task<Dictionary<Guid, MessageAttachmentDto>> GetPublishedTourCardsAsync(List<Guid> tourIds)
    {
        if (tourIds.Count == 0)
        {
            return [];
        }

        var cards = await _explorationApi.GetTourCardsAsync(tourIds);
        return cards.Values.Where(card => card.IsPublished).ToDictionary(
            card => card.TourId,
            card => new MessageAttachmentDto(
                MessageAttachmentType.Tour, card.TourId, true, card.Name, card.Description));
    }

    private async Task<Dictionary<Guid, MessageAttachmentDto>> GetPublishedBlogCardsAsync(List<Guid> blogIds)
    {
        if (blogIds.Count == 0)
        {
            return [];
        }

        var cards = await _blogReadRepository.GetPublishedCardsAsync(blogIds);
        return cards.ToDictionary(
            card => card.BlogId,
            card => new MessageAttachmentDto(
                MessageAttachmentType.Blog, card.BlogId, true, card.Title, card.Description));
    }

    private static List<Guid> ReferenceIdsOf(
        List<MessageAttachmentDto> attachments, MessageAttachmentType type) =>
        attachments.Where(attachment => attachment.Type == type)
            .Select(attachment => attachment.ReferenceId).Distinct().ToList();
}

using Exploration.Contracts;
using Identity.Contracts;
using Shared.Domain.Conversations;
using Shared.Domain.Exceptions;
using Social.Application.Blogs;
using Social.Application.Conversations;
using Social.Domain.Conversations;

namespace Social.Application.DirectConversationMessaging;

public sealed class DirectConversationMessagingService
{
    private readonly IConversationRepository _conversationRepository;
    private readonly IChatMessageRepository _messageRepository;
    private readonly IBlogRepository _blogRepository;
    private readonly IIdentityApi _identityApi;
    private readonly IExplorationApi _explorationApi;
    private readonly IConversationNotifier _notifier;
    private readonly ConversationReader _conversationReader;
    private readonly UserConnectionLoader _connectionLoader;
    private readonly MessageAttachmentVerifier _attachmentVerifier;
    private readonly DirectMessenger _messenger;
    private readonly IUnitOfWork _unitOfWork;

    public DirectConversationMessagingService(
        IConversationRepository conversationRepository,
        IChatMessageRepository messageRepository,
        IBlogRepository blogRepository,
        IIdentityApi identityApi,
        IExplorationApi explorationApi,
        IConversationNotifier notifier,
        ConversationReader conversationReader,
        UserConnectionLoader connectionLoader,
        MessageAttachmentVerifier attachmentVerifier,
        DirectMessenger messenger,
        IUnitOfWork unitOfWork)
    {
        _conversationRepository = conversationRepository;
        _messageRepository = messageRepository;
        _blogRepository = blogRepository;
        _identityApi = identityApi;
        _explorationApi = explorationApi;
        _notifier = notifier;
        _conversationReader = conversationReader;
        _connectionLoader = connectionLoader;
        _attachmentVerifier = attachmentVerifier;
        _messenger = messenger;
        _unitOfWork = unitOfWork;
    }

    public async Task<Guid> OpenDirectAsync(Guid userId, Guid otherUserId)
    {
        var candidate = Conversation.CreateDirect(userId, otherUserId);
        var existing = await _conversationRepository.GetDirectAsync(userId, otherUserId);
        if (existing is not null)
        {
            return existing.Id;
        }

        if (await _identityApi.GetUserByIdAsync(otherUserId) is null)
        {
            throw new NotFoundException($"User {otherUserId} does not exist.");
        }

        _conversationRepository.Add(candidate);
        await _unitOfWork.SaveChangesAsync();
        return candidate.Id;
    }

    public async Task<Guid> SendAsync(Guid userId, Guid conversationId, SendMessageDto dto)
    {
        var conversation = await RequireConversation(conversationId);
        if (!conversation.CanBeReadBy(userId))
        {
            // The same answer as for a missing conversation, so an outsider learns nothing about it.
            throw new NotFoundException($"Conversation {conversationId} does not exist.");
        }

        var connection = await LoadConnectionAsync(conversation, userId);
        var attachment = dto.Attachment is null ? null : await AttachAsync(dto.Attachment);
        var message = _messenger.Send(
            conversation, userId, dto.Content, attachment, connection, DateTime.UtcNow);
        _messageRepository.Add(message);
        await _unitOfWork.SaveChangesAsync();
        await _notifier.MessageSentAsync(conversationId);
        return message.Id;
    }

    public async Task EditAsync(Guid userId, Guid messageId, EditMessageDto dto)
    {
        var message = await _messageRepository.GetByIdAsync(messageId)
            ?? throw new NotFoundException($"Message {messageId} does not exist.");
        var conversation = await RequireConversation(message.ConversationId);
        if (!conversation.CanBeReadBy(userId))
        {
            // The same answer as for a missing message, so an outsider learns nothing about it.
            throw new NotFoundException($"Message {messageId} does not exist.");
        }

        var connection = await LoadConnectionAsync(conversation, userId);
        _messenger.Edit(message, userId, dto.Content, connection, DateTime.UtcNow);
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task DeleteAsync(Guid userId, Guid messageId)
    {
        var message = await _messageRepository.GetByIdAsync(messageId)
            ?? throw new NotFoundException($"Message {messageId} does not exist.");
        var conversation = await RequireConversation(message.ConversationId);
        conversation.EnsureCanDeleteMessage(userId, message);
        message.Delete(DateTime.UtcNow);
        await _unitOfWork.SaveChangesAsync();
        await _notifier.MessageDeletedAsync(conversation.Id);
    }

    public async Task MarkAsReadAsync(Guid userId, Guid conversationId)
    {
        var conversation = await RequireConversation(conversationId);
        var messages = await _messageRepository.GetUnreadFromOthersAsync(conversationId, userId);
        _conversationReader.MarkAsRead(conversation, userId, messages, DateTime.UtcNow);
        await _unitOfWork.SaveChangesAsync();
    }

    private Task<UserConnection> LoadConnectionAsync(Conversation conversation, Guid userId)
    {
        var otherParticipant = conversation.Participants.First(participant => participant.UserId != userId);
        return _connectionLoader.LoadAsync(userId, otherParticipant.UserId);
    }

    private Task<MessageAttachment> AttachAsync(SendAttachmentDto dto)
    {
        _attachmentVerifier.EnsureSupportedType(dto.Type);

        return dto.Type switch
        {
            MessageAttachmentType.Tour => AttachTourAsync(dto.ReferenceId),
            MessageAttachmentType.Blog => AttachBlogAsync(dto.ReferenceId),
            _ => throw new ArgumentOutOfRangeException(nameof(dto))
        };
    }

    private async Task<MessageAttachment> AttachTourAsync(Guid tourId)
    {
        var cards = await _explorationApi.GetTourCardsAsync([tourId]);
        var card = cards.GetValueOrDefault(tourId)
            ?? throw new NotFoundException($"Tour {tourId} does not exist.");

        return _attachmentVerifier.AttachTour(tourId, card.IsPublished);
    }

    private async Task<MessageAttachment> AttachBlogAsync(Guid blogId)
    {
        var blog = await _blogRepository.GetByIdAsync(blogId)
            ?? throw new NotFoundException($"Blog {blogId} does not exist.");

        return _attachmentVerifier.AttachBlog(blog);
    }

    private async Task<Conversation> RequireConversation(Guid id) =>
        await _conversationRepository.GetByIdAsync(id)
        ?? throw new NotFoundException($"Conversation {id} does not exist.");
}

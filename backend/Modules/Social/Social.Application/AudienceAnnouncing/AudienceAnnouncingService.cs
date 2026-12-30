using Exploration.Contracts;
using Social.Application.Audiences;
using Social.Application.Conversations;
using Social.Domain.Audiences;

namespace Social.Application.AudienceAnnouncing;

public sealed class AudienceAnnouncingService
{
    private readonly IAudienceAnnouncementRepository _announcementRepository;
    private readonly IAudienceMembershipRepository _membershipRepository;
    private readonly IConversationRepository _conversationRepository;
    private readonly IChatMessageRepository _messageRepository;
    private readonly IExplorationApi _explorationApi;
    private readonly AudienceAnnouncer _announcer;
    private readonly IConversationNotifier _notifier;
    private readonly IUnitOfWork _unitOfWork;

    public AudienceAnnouncingService(
        IAudienceAnnouncementRepository announcementRepository,
        IAudienceMembershipRepository membershipRepository,
        IConversationRepository conversationRepository,
        IChatMessageRepository messageRepository,
        IExplorationApi explorationApi,
        AudienceAnnouncer announcer,
        IConversationNotifier notifier,
        IUnitOfWork unitOfWork)
    {
        _announcementRepository = announcementRepository;
        _membershipRepository = membershipRepository;
        _conversationRepository = conversationRepository;
        _messageRepository = messageRepository;
        _explorationApi = explorationApi;
        _announcer = announcer;
        _notifier = notifier;
        _unitOfWork = unitOfWork;
    }

    /// <summary>
    /// Returns the number of members who received the announcement.
    /// </summary>
    public async Task<int> AnnounceAsync(Guid authorId, AnnounceTourDto dto)
    {
        var tour = await FindPublishedTourAsync(authorId, dto.TourId);
        var memberships = await _membershipRepository.GetActiveByAuthorAsync(authorId);
        var previousAnnouncements = await _announcementRepository.GetByTourAsync(dto.TourId);
        var memberIds = memberships.Select(membership => membership.TouristId).ToList();
        var conversations = await _conversationRepository.GetDirectWithUsersAsync(authorId, memberIds);

        var delivery = _announcer.Announce(
            authorId, tour, dto.Text, memberships, previousAnnouncements, conversations, DateTime.UtcNow);

        _announcementRepository.Add(delivery.Announcement);
        delivery.NewConversations.ForEach(_conversationRepository.Add);
        delivery.Messages.ForEach(_messageRepository.Add);
        await _unitOfWork.SaveChangesAsync();

        foreach (var message in delivery.Messages)
        {
            await _notifier.MessageSentAsync(message.ConversationId);
        }

        return delivery.Announcement.Recipients.Count;
    }

    private async Task<PublishedTour?> FindPublishedTourAsync(Guid authorId, Guid tourId)
    {
        var publishedTourIds = await _explorationApi.GetPublishedTourIdsByAuthorAsync(authorId);
        return publishedTourIds.Contains(tourId) ? new PublishedTour(tourId, authorId) : null;
    }
}

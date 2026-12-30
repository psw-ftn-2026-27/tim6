using Exploration.Contracts;
using Shared.Domain;
using Social.Application.Audiences;
using Social.Application.Conversations;
using Social.Domain.Audiences;

namespace Social.Application.AudienceAnnouncing;

public sealed class AudienceAnnouncingQueries
{
    private readonly IAudienceAnnouncementRepository _announcementRepository;
    private readonly IAudienceAnnouncementReadRepository _announcementReadRepository;
    private readonly IChatMessageRepository _messageRepository;
    private readonly AnnouncementEffectAnalyzer _effectAnalyzer;
    private readonly IExplorationApi _explorationApi;

    public AudienceAnnouncingQueries(
        IAudienceAnnouncementRepository announcementRepository,
        IAudienceAnnouncementReadRepository announcementReadRepository,
        IChatMessageRepository messageRepository,
        AnnouncementEffectAnalyzer effectAnalyzer,
        IExplorationApi explorationApi)
    {
        _announcementRepository = announcementRepository;
        _announcementReadRepository = announcementReadRepository;
        _messageRepository = messageRepository;
        _effectAnalyzer = effectAnalyzer;
        _explorationApi = explorationApi;
    }

    public async Task<List<AnnounceableTourDto>> GetAnnounceableToursAsync(Guid authorId)
    {
        var publishedTourIds = await _explorationApi.GetPublishedTourIdsByAuthorAsync(authorId);
        var announcedTourIds = await _announcementReadRepository.GetAnnouncedTourIdsAsync(authorId);
        var announceableTourIds = publishedTourIds.Except(announcedTourIds).ToList();

        var tours = await _explorationApi.GetTourCardsAsync(announceableTourIds);
        return announceableTourIds
            .Where(tours.ContainsKey)
            .Select(tourId => new AnnounceableTourDto(tourId, tours[tourId].Name))
            .ToList();
    }

    public async Task<PageResult<MyAnnouncementDto>> GetMyAnnouncementsAsync(Guid authorId, int page, int pageSize)
    {
        page = Math.Max(page, 1);
        pageSize = Math.Clamp(pageSize, 1, 100);

        var announcements = await _announcementRepository.GetByAuthorAsync(authorId, page, pageSize);
        var tours = await _explorationApi.GetTourCardsAsync(
            announcements.Items.Select(announcement => announcement.TourId));

        var items = new List<MyAnnouncementDto>();
        foreach (var announcement in announcements.Items)
        {
            var effect = await MeasureEffectAsync(announcement);
            items.Add(ToDto(announcement, tours.GetValueOrDefault(announcement.TourId)?.Name, effect));
        }

        return new PageResult<MyAnnouncementDto>(items, announcements.TotalCount);
    }

    private async Task<AnnouncementEffect> MeasureEffectAsync(AudienceAnnouncement announcement)
    {
        var messages = await _messageRepository.GetByIdsAsync(
            announcement.Recipients.Select(recipient => recipient.MessageId).ToList());
        var activityByMember = await _explorationApi.GetTourActivityByUsersAsync(
            announcement.TourId, announcement.Recipients.Select(recipient => recipient.MemberId));
        var tourActivities = activityByMember
            .Select(member => new TourActivity(member.Key, member.Value.LastStartedAt, member.Value.LastCompletedAt))
            .ToList();

        return _effectAnalyzer.Measure(announcement, messages, tourActivities);
    }

    private static MyAnnouncementDto ToDto(
        AudienceAnnouncement announcement, string? tourName, AnnouncementEffect effect)
    {
        return new MyAnnouncementDto(
            announcement.Id,
            announcement.TourId,
            tourName,
            announcement.Text.Value,
            announcement.SentAt,
            effect.ReceivedCount,
            effect.ReadCount,
            effect.StartedCount,
            effect.CompletedCount);
    }
}

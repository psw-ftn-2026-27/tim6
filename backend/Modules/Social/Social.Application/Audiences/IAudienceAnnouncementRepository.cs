using Shared.Domain;
using Social.Domain.Audiences;

namespace Social.Application.Audiences;

public interface IAudienceAnnouncementRepository
{
    Task<List<AudienceAnnouncement>> GetByTourAsync(Guid tourId);

    /// <summary>
    /// The author's announcements from the newest one.
    /// </summary>
    Task<PageResult<AudienceAnnouncement>> GetByAuthorAsync(Guid authorId, int page, int pageSize);

    void Add(AudienceAnnouncement announcement);
}

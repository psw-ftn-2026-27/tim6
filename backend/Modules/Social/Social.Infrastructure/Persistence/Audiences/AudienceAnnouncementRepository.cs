using Microsoft.EntityFrameworkCore;
using Shared.Domain;
using Social.Application.Audiences;
using Social.Domain.Audiences;

namespace Social.Infrastructure.Persistence.Audiences;

internal sealed class AudienceAnnouncementRepository : IAudienceAnnouncementRepository
{
    private readonly SocialDbContext _dbContext;

    public AudienceAnnouncementRepository(SocialDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<List<AudienceAnnouncement>> GetByTourAsync(Guid tourId)
    {
        return _dbContext.AudienceAnnouncements
            .Where(announcement => announcement.TourId == tourId)
            .ToListAsync();
    }

    public async Task<PageResult<AudienceAnnouncement>> GetByAuthorAsync(Guid authorId, int page, int pageSize)
    {
        var announcements = _dbContext.AudienceAnnouncements
            .Where(announcement => announcement.AuthorId == authorId);

        var totalCount = await announcements.CountAsync();
        var items = await announcements
            .OrderByDescending(announcement => announcement.SentAt)
            .ThenByDescending(announcement => announcement.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return new PageResult<AudienceAnnouncement>(items, totalCount);
    }

    public void Add(AudienceAnnouncement announcement)
    {
        _dbContext.AudienceAnnouncements.Add(announcement);
    }
}

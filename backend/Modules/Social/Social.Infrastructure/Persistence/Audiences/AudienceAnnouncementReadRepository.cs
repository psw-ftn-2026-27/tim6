using Microsoft.EntityFrameworkCore;
using Social.Application.Audiences;

namespace Social.Infrastructure.Persistence.Audiences;

internal sealed class AudienceAnnouncementReadRepository : IAudienceAnnouncementReadRepository
{
    private readonly SocialDbContext _dbContext;

    public AudienceAnnouncementReadRepository(SocialDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<List<Guid>> GetAnnouncedTourIdsAsync(Guid authorId)
    {
        return _dbContext.AudienceAnnouncements
            .Where(announcement => announcement.AuthorId == authorId)
            .Select(announcement => announcement.TourId)
            .ToListAsync();
    }
}

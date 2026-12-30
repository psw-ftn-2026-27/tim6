using Microsoft.EntityFrameworkCore;
using Social.Application.Audiences;
using Social.Domain.Audiences;

namespace Social.Infrastructure.Persistence.Audiences;

internal sealed class AudienceMembershipRepository : IAudienceMembershipRepository
{
    private readonly SocialDbContext _dbContext;

    public AudienceMembershipRepository(SocialDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<List<AudienceMembership>> GetByTouristAsync(Guid touristId)
    {
        return _dbContext.AudienceMemberships
            .Where(membership => membership.TouristId == touristId)
            .ToListAsync();
    }

    public Task<List<AudienceMembership>> GetActiveByAuthorAsync(Guid authorId)
    {
        return _dbContext.AudienceMemberships
            .Where(membership => membership.AuthorId == authorId && membership.LeftAt == null)
            .ToListAsync();
    }

    public Task<AudienceMembership?> GetActiveAsync(Guid touristId, Guid authorId)
    {
        return _dbContext.AudienceMemberships.FirstOrDefaultAsync(membership =>
            membership.TouristId == touristId && membership.AuthorId == authorId && membership.LeftAt == null);
    }

    public void Add(AudienceMembership membership)
    {
        _dbContext.AudienceMemberships.Add(membership);
    }
}

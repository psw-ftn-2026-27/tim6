using Microsoft.EntityFrameworkCore;
using Social.Application.AudienceMembership;
using Social.Application.Audiences;

namespace Social.Infrastructure.Persistence.Audiences;

internal sealed class AudienceMembershipReadRepository : IAudienceMembershipReadRepository
{
    private readonly SocialDbContext _dbContext;

    public AudienceMembershipReadRepository(SocialDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<List<MyAudienceDto>> GetActiveByTouristAsync(Guid touristId)
    {
        return _dbContext.AudienceMemberships
            .Where(membership => membership.TouristId == touristId && membership.LeftAt == null)
            .OrderByDescending(membership => membership.JoinedAt)
            .Select(membership => new MyAudienceDto(
                membership.AuthorId, null, membership.OriginTourId, null, membership.JoinedAt))
            .ToListAsync();
    }
}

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

    public Task<List<Guid>> GetUserIdsInSharedAudienceAsync(Guid userId, List<Guid> otherUserIds)
    {
        return _dbContext.AudienceMemberships
            .Where(membership => membership.LeftAt == null &&
                ((membership.TouristId == userId && otherUserIds.Contains(membership.AuthorId)) ||
                 (membership.AuthorId == userId && otherUserIds.Contains(membership.TouristId))))
            .Select(membership => membership.TouristId == userId ? membership.AuthorId : membership.TouristId)
            .Distinct()
            .ToListAsync();
    }
}

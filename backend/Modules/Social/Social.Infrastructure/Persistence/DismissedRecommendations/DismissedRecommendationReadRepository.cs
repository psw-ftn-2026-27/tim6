using Microsoft.EntityFrameworkCore;
using Social.Application.DismissedRecommendations;

namespace Social.Infrastructure.Persistence.DismissedRecommendations;

internal sealed class DismissedRecommendationReadRepository : IDismissedRecommendationReadRepository
{
    private readonly SocialDbContext _dbContext;

    public DismissedRecommendationReadRepository(SocialDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<List<Guid>> GetDismissedUserIdsAsync(Guid dismisserId)
    {
        return _dbContext.DismissedRecommendations
            .Where(dismissed => dismissed.DismisserId == dismisserId)
            .Select(dismissed => dismissed.DismissedUserId)
            .ToListAsync();
    }
}

using Microsoft.EntityFrameworkCore;
using Social.Application.DismissedRecommendations;
using Social.Domain.DismissedRecommendations;

namespace Social.Infrastructure.Persistence.DismissedRecommendations;

internal sealed class DismissedRecommendationRepository : IDismissedRecommendationRepository
{
    private readonly SocialDbContext _dbContext;

    public DismissedRecommendationRepository(SocialDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<DismissedRecommendation?> GetAsync(Guid dismisserId, Guid dismissedUserId)
    {
        return _dbContext.DismissedRecommendations.FirstOrDefaultAsync(dismissed =>
            dismissed.DismisserId == dismisserId && dismissed.DismissedUserId == dismissedUserId);
    }

    public void Add(DismissedRecommendation dismissedRecommendation)
    {
        _dbContext.DismissedRecommendations.Add(dismissedRecommendation);
    }
}

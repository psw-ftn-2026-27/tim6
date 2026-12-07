using Exploration.Application.TourReviews;
using Exploration.Domain.TourReviews;
using Microsoft.EntityFrameworkCore;

namespace Exploration.Infrastructure.Persistence.TourReviews;

internal sealed class TourReviewRepository : ITourReviewRepository
{
    private readonly ExplorationDbContext _dbContext;

    public TourReviewRepository(ExplorationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<TourReview?> GetByTourAndTouristAsync(Guid tourId, Guid touristId)
    {
        return _dbContext.TourReviews.FirstOrDefaultAsync(review =>
            review.TourId == tourId && review.TouristId == touristId);
    }

    public void Add(TourReview review)
    {
        _dbContext.TourReviews.Add(review);
    }
}

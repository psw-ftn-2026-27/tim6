using Exploration.Application.TourBrowsing;
using Exploration.Application.TourReviewing;
using Exploration.Application.TourReviews;
using Exploration.Domain.TourReviews;
using Microsoft.EntityFrameworkCore;
using Shared.Domain;

namespace Exploration.Infrastructure.Persistence.TourReviews;

internal sealed class TourReviewReadRepository : ITourReviewReadRepository
{
    private const int LowestRating = 1;
    private const int HighestRating = 5;

    private readonly ExplorationDbContext _dbContext;

    public TourReviewReadRepository(ExplorationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<TourReviewDto?> GetByTourAndTouristAsync(Guid tourId, Guid touristId)
    {
        return _dbContext.TourReviews
            .Where(review => review.TourId == tourId && review.TouristId == touristId)
            .Select(review => new TourReviewDto(
                review.Id,
                review.Rating.Value,
                review.Comment,
                review.Images,
                review.CompletionPercentage,
                review.CreatedAt,
                review.LastModifiedAt))
            .FirstOrDefaultAsync();
    }

    public async Task<TourReviewSummaryDto> GetSummaryAsync(Guid tourId)
    {
        var counts = await _dbContext.TourReviews
            .Where(review => review.TourId == tourId)
            .GroupBy(review => review.Rating.Value)
            .Select(group => new RatingCountDto(group.Key, group.Count()))
            .ToListAsync();

        var distribution = Enumerable.Range(LowestRating, HighestRating - LowestRating + 1)
            .Select(rating => new RatingCountDto(
                rating,
                counts.SingleOrDefault(count => count.Rating == rating)?.Count ?? 0))
            .ToList();
        var totalCount = distribution.Sum(count => count.Count);
        double? averageRating = totalCount == 0
            ? null
            : (double)distribution.Sum(count => count.Rating * count.Count) / totalCount;

        return new TourReviewSummaryDto(averageRating, totalCount, distribution);
    }

    public async Task<PageResult<PublicTourReviewDto>> GetByTourAsync(Guid tourId, TourReviewSort sort, int page, int pageSize)
    {
        var reviews = _dbContext.TourReviews.Where(review => review.TourId == tourId);

        var totalCount = await reviews.CountAsync();
        var items = await Order(reviews, sort)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(review => new PublicTourReviewDto(
                review.Id,
                review.TouristId,
                null,
                review.Rating.Value,
                review.Comment,
                review.Images,
                review.CompletionPercentage,
                review.CreatedAt))
            .ToListAsync();

        return new PageResult<PublicTourReviewDto>(items, totalCount);
    }

    private static IQueryable<TourReview> Order(IQueryable<TourReview> reviews, TourReviewSort sort)
    {
        return sort switch
        {
            TourReviewSort.Oldest => reviews
                .OrderBy(review => review.CreatedAt)
                .ThenBy(review => review.Id),
            TourReviewSort.HighestRating => reviews
                .OrderByDescending(review => review.Rating.Value)
                .ThenByDescending(review => review.CreatedAt)
                .ThenByDescending(review => review.Id),
            TourReviewSort.LowestRating => reviews
                .OrderBy(review => review.Rating.Value)
                .ThenByDescending(review => review.CreatedAt)
                .ThenByDescending(review => review.Id),
            _ => reviews
                .OrderByDescending(review => review.CreatedAt)
                .ThenByDescending(review => review.Id)
        };
    }
}

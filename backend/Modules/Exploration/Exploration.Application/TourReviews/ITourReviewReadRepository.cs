using Exploration.Application.TourReviewing;

namespace Exploration.Application.TourReviews;

public interface ITourReviewReadRepository
{
    Task<TourReviewDto?> GetByTourAndTouristAsync(Guid tourId, Guid touristId);
}

using Exploration.Domain.TourReviews;

namespace Exploration.Application.TourReviews;

public interface ITourReviewRepository
{
    Task<TourReview?> GetByTourAndTouristAsync(Guid tourId, Guid touristId);
    void Add(TourReview review);
}

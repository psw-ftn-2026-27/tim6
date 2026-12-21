using Exploration.Application.TourBrowsing;
using Exploration.Application.TourReviewing;
using Shared.Domain;

namespace Exploration.Application.TourReviews;

public interface ITourReviewReadRepository
{
    Task<TourReviewDto?> GetByTourAndTouristAsync(Guid tourId, Guid touristId);
    Task<TourReviewSummaryDto> GetSummaryAsync(Guid tourId);
    Task<PageResult<PublicTourReviewDto>> GetByTourAsync(Guid tourId, TourReviewSort sort, int page, int pageSize);
}

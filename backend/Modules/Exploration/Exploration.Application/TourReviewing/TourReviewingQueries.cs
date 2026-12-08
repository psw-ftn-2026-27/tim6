using Exploration.Application.TourExecutions;
using Exploration.Application.TourReviews;
using Exploration.Domain.TourReviews;
using Payment.Contracts;

namespace Exploration.Application.TourReviewing;

public sealed class TourReviewingQueries
{
    private readonly ITourReviewReadRepository _reviewReadRepository;
    private readonly ITourExecutionRepository _executionRepository;
    private readonly IPaymentApi _paymentApi;
    private readonly TourReviewer _tourReviewer;

    public TourReviewingQueries(
        ITourReviewReadRepository reviewReadRepository,
        ITourExecutionRepository executionRepository,
        IPaymentApi paymentApi,
        TourReviewer tourReviewer)
    {
        _reviewReadRepository = reviewReadRepository;
        _executionRepository = executionRepository;
        _paymentApi = paymentApi;
        _tourReviewer = tourReviewer;
    }

    public async Task<MyReviewStateDto> GetMyReviewStateAsync(Guid touristId, Guid tourId)
    {
        var isPurchased = await _paymentApi.HasPurchasedAsync(touristId, tourId);
        var executions = await _executionRepository.GetAllForTourAsync(touristId, tourId);
        var refusalReason = _tourReviewer.GetRefusalReason(isPurchased, executions, DateTime.UtcNow);
        var review = await _reviewReadRepository.GetByTourAndTouristAsync(tourId, touristId);

        return new MyReviewStateDto(isPurchased, review, refusalReason is null, refusalReason);
    }
}

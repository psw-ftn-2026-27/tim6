using Exploration.Application.TourExecutions;
using Exploration.Application.TourReviews;
using Exploration.Domain.TourReviews;
using Payment.Contracts;
using Shared.Domain.Exceptions;

namespace Exploration.Application.TourReviewing;

public sealed class TourReviewingService
{
    private readonly ITourReviewRepository _reviewRepository;
    private readonly ITourExecutionRepository _executionRepository;
    private readonly IPaymentApi _paymentApi;
    private readonly TourReviewer _tourReviewer;
    private readonly IUnitOfWork _unitOfWork;

    public TourReviewingService(
        ITourReviewRepository reviewRepository,
        ITourExecutionRepository executionRepository,
        IPaymentApi paymentApi,
        TourReviewer tourReviewer,
        IUnitOfWork unitOfWork)
    {
        _reviewRepository = reviewRepository;
        _executionRepository = executionRepository;
        _paymentApi = paymentApi;
        _tourReviewer = tourReviewer;
        _unitOfWork = unitOfWork;
    }

    public async Task WriteAsync(Guid touristId, Guid tourId, SaveTourReviewDto dto)
    {
        var isPurchased = await _paymentApi.HasPurchasedAsync(touristId, tourId);
        var executions = await _executionRepository.GetAllForTourAsync(touristId, tourId);
        var existingReview = await _reviewRepository.GetByTourAndTouristAsync(tourId, touristId);

        var review = _tourReviewer.Write(tourId, touristId, isPurchased, executions, existingReview, DateTime.UtcNow,
            dto.Rating, dto.Comment, dto.Images);
        _reviewRepository.Add(review);
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task EditAsync(Guid touristId, Guid tourId, SaveTourReviewDto dto)
    {
        var review = await _reviewRepository.GetByTourAndTouristAsync(tourId, touristId);
        if (review is null)
        {
            throw new NotFoundException($"You have no review of tour {tourId}.");
        }
        var isPurchased = await _paymentApi.HasPurchasedAsync(touristId, tourId);
        var executions = await _executionRepository.GetAllForTourAsync(touristId, tourId);

        _tourReviewer.Edit(review, isPurchased, executions, DateTime.UtcNow, dto.Rating, dto.Comment, dto.Images);
        await _unitOfWork.SaveChangesAsync();
    }
}

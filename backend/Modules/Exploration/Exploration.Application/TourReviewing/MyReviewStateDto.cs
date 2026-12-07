namespace Exploration.Application.TourReviewing;

public sealed record MyReviewStateDto(
    bool IsPurchased,
    TourReviewDto? Review,
    bool CanWriteOrEdit,
    string? RefusalReason);

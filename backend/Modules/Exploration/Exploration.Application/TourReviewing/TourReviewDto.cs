namespace Exploration.Application.TourReviewing;

public sealed record TourReviewDto(
    Guid Id,
    int Rating,
    string Comment,
    List<string> Images,
    double CompletionPercentage,
    DateTime CreatedAt,
    DateTime? LastModifiedAt);

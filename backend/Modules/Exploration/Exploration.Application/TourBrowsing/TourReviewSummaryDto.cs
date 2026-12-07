namespace Exploration.Application.TourBrowsing;

public sealed record TourReviewSummaryDto(
    double? AverageRating,
    int TotalCount,
    List<RatingCountDto> Distribution);

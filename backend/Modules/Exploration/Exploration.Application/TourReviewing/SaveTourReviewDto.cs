namespace Exploration.Application.TourReviewing;

public sealed record SaveTourReviewDto(int Rating, string Comment, List<string> Images);

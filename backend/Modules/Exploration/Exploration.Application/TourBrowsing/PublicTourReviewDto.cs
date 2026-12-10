namespace Exploration.Application.TourBrowsing;

public sealed record PublicTourReviewDto(
    Guid Id,
    Guid TouristId,
    string? AuthorEmail,
    int Rating,
    string Comment,
    List<string> Images,
    double CompletionPercentage,
    DateTime CreatedAt);

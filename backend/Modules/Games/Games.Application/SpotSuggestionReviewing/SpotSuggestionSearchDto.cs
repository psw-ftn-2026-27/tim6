using Games.Domain.SpotSuggestions;

namespace Games.Application.SpotSuggestionReviewing;

// What the administrator asked for in the list of suggestions. An empty filter filters nothing.
// The point is known only when both coordinates are given; without a radius it only orders the
// list. The period includes both of its ends.
public sealed record SpotSuggestionSearchDto(
    string? SearchTerm = null,
    SpotCategory? Category = null,
    SpotSuggestionStatus? Status = null,
    DateTime? SubmittedFrom = null,
    DateTime? SubmittedTo = null,
    double? Latitude = null,
    double? Longitude = null,
    double? RadiusInMeters = null,
    SpotSuggestionSort Sort = SpotSuggestionSort.Newest,
    int Page = 1,
    int PageSize = 20);

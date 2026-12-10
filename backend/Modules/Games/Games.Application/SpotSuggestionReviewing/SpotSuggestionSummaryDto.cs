using Games.Application.Challenges;
using Games.Domain.SpotSuggestions;

namespace Games.Application.SpotSuggestionReviewing;

// One row of the list and one pin on its map.
public sealed record SpotSuggestionSummaryDto(
    Guid Id,
    string Name,
    SpotCategory Category,
    DateTime SubmittedAt,
    SpotSuggestionStatus Status,
    LocationDto Location);

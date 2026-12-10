using Games.Application.SpotSuggestions;
using Games.Domain.SpotSuggestions;

namespace Games.Application.SpotSuggesting;

// Description, photos and clues fill the edit form of a pending suggestion.
public sealed record SpotSuggestionDto(
    Guid Id,
    string Name,
    string Description,
    SpotCategory Category,
    List<string> Photos,
    List<ClueDto> Clues,
    DateTime SubmittedAt,
    SpotSuggestionStatus Status,
    string? RejectionReason);

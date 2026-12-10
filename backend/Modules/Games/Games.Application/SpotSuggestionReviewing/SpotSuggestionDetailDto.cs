using Games.Application.Challenges;
using Games.Application.SpotSuggestions;
using Games.Domain.SpotSuggestions;

namespace Games.Application.SpotSuggestionReviewing;

// The suggestion with the spot bank entries and challenges around it, within
// SurroundingsRadiusInMeters, so the page draws the circle the server searched.
public sealed record SpotSuggestionDetailDto(
    Guid Id,
    string Name,
    string Description,
    SpotCategory Category,
    LocationDto Location,
    List<string> Photos,
    List<ClueDto> Clues,
    DateTime SubmittedAt,
    SpotSuggestionStatus Status,
    string? RejectionReason,
    double SurroundingsRadiusInMeters,
    List<NearbySpotBankEntryDto> NearbySpotBankEntries,
    List<NearbyChallengeDto> NearbyChallenges);

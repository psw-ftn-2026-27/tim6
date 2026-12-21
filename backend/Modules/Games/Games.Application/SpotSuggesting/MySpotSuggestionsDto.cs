namespace Games.Application.SpotSuggesting;

// The page derives the pending count from the list and compares it with MaxPending.
public sealed record MySpotSuggestionsDto(List<SpotSuggestionDto> Suggestions, int MaxPending);

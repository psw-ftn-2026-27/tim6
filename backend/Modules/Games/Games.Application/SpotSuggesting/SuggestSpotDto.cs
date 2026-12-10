using Games.Application.Challenges;
using Games.Application.SpotSuggestions;
using Games.Domain.SpotSuggestions;

namespace Games.Application.SpotSuggesting;

// Position is where the explorer is while suggesting, read by their page from the shared position.
public sealed record SuggestSpotDto(
    string Name,
    string Description,
    SpotCategory Category,
    LocationDto Location,
    List<string> Photos,
    List<ClueDto> Clues,
    LocationDto Position);

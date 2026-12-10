using Games.Application.SpotSuggestions;
using Games.Domain.SpotSuggestions;

namespace Games.Application.SpotSuggesting;

// Everything but the location, which an edit does not change.
public sealed record EditSpotDto(
    string Name,
    string Description,
    SpotCategory Category,
    List<string> Photos,
    List<ClueDto> Clues);

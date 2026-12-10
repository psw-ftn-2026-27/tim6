using Games.Application.SpotSuggestions;
using Games.Domain.SpotSuggestions;

namespace Games.Application.SpotSuggesting;

public sealed class SpotSuggestingQueries
{
    private readonly ISpotSuggestionReadRepository _suggestionReadRepository;

    public SpotSuggestingQueries(ISpotSuggestionReadRepository suggestionReadRepository)
    {
        _suggestionReadRepository = suggestionReadRepository;
    }

    // Only the explorer's own suggestions (P7); an explorer has few, so the list is not paged.
    public async Task<MySpotSuggestionsDto> GetMySuggestionsAsync(Guid explorerId)
    {
        var suggestions = await _suggestionReadRepository.GetByAuthorAsync(explorerId);
        return new MySpotSuggestionsDto(suggestions, SpotSuggester.MaxPending);
    }
}

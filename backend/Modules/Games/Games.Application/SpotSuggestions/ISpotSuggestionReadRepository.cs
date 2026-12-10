using Games.Application.SpotSuggesting;

namespace Games.Application.SpotSuggestions;

public interface ISpotSuggestionReadRepository
{
    Task<List<SpotSuggestionDto>> GetByAuthorAsync(Guid authorId);
}

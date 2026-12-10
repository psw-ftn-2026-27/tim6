using Games.Domain.Challenges;
using Games.Domain.SpotSuggestions;

namespace Games.Application.SpotSuggestions;

public interface ISpotSuggestionRepository
{
    Task<SpotSuggestion?> GetByIdAsync(Guid id);
    Task<List<SpotSuggestion>> GetByAuthorAsync(Guid authorId);
    // Every suggestion of any author and state in an area that covers the circle around the location;
    // the domain decides which of them is close enough to matter.
    Task<List<SpotSuggestion>> GetAroundAsync(Location location, double radiusInMeters);
    void Add(SpotSuggestion suggestion);
    void Remove(SpotSuggestion suggestion);
}

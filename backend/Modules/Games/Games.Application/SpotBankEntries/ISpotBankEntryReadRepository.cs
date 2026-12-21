using Games.Application.SpotSuggestionReviewing;
using Games.Domain.Challenges;

namespace Games.Application.SpotBankEntries;

public interface ISpotBankEntryReadRepository
{
    // Every entry in an area that covers the circle around the location; the caller keeps those
    // within the radius.
    Task<List<NearbySpotBankEntryDto>> GetAroundAsync(Location location, double radiusInMeters);
}

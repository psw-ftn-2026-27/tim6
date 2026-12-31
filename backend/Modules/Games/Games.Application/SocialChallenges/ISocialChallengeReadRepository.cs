using Games.Application.ChallengeMap;
using Games.Application.SocialChallengeAuthoring;
using Games.Application.SpotSuggestionReviewing;
using Games.Domain.Challenges;

namespace Games.Application.SocialChallenges;

public interface ISocialChallengeReadRepository
{
    Task<List<SocialChallengeDto>> GetAllAsync();
    Task<List<SocialChallengeOnMapDto>> GetPublishedForMapAsync(Guid touristId);
    // Every challenge that is not archived and has a location in an area that covers the circle
    // around the location, drafts included; the caller keeps those within the radius.
    Task<List<NearbyChallengeDto>> GetAroundAsync(Location location, double radiusInMeters);
    // The XP of all published ones together, zero when there is none.
    Task<int> SumPublishedXpAsync();
}

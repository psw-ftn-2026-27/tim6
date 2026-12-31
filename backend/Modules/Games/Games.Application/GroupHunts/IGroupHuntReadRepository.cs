using Games.Application.ChallengeMap;
using Games.Application.GroupHuntAuthoring;
using Games.Application.GroupHuntPlaying;
using Games.Application.GroupHuntWaiting;

namespace Games.Application.GroupHunts;

public interface IGroupHuntReadRepository
{
    Task<List<GroupHuntSummaryDto>> GetAllAsync();
    Task<GroupHuntDto?> GetAsync(Guid id);
    // Without stations and clues, so the map does not reveal the hidden points (P7).
    Task<List<GroupHuntOnMapDto>> GetPublishedForMapAsync(Guid touristId);
    // Without stations and clues; null for a draft, which explorers do not see.
    Task<WaitingRoomHuntDto?> GetForWaitingRoomAsync(Guid id);
    // Only the name and the station photos, without clues or hidden points.
    Task<RunHuntDto?> GetForRunAsync(Guid id);
    // The XP of all published ones together, zero when there is none.
    Task<int> SumPublishedXpAsync();
}

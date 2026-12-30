using Games.Application.ChallengeMap;
using Games.Application.GroupHuntAuthoring;
using Games.Application.GroupHuntWaiting;

namespace Games.Application.GroupHunts;

public interface IGroupHuntReadRepository
{
    Task<List<GroupHuntSummaryDto>> GetAllAsync();
    Task<GroupHuntDto?> GetAsync(Guid id);
    // Without stations and clues, so the map does not reveal the hidden points (P7).
    Task<List<GroupHuntOnMapDto>> GetPublishedForMapAsync();
    // Without stations and clues; null for a draft, which explorers do not see.
    Task<WaitingRoomHuntDto?> GetForWaitingRoomAsync(Guid id);
}

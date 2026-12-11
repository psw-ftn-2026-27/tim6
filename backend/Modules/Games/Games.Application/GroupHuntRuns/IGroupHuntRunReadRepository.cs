using Games.Application.GroupHuntWaiting;

namespace Games.Application.GroupHuntRuns;

public interface IGroupHuntRunReadRepository
{
    // The most recently formed group of the hunt that the tourist is a member of, or null.
    Task<GroupHuntRunDto?> GetLatestWithMemberAsync(Guid huntId, Guid touristId);
}

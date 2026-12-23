using Games.Domain.HuntWaitingRooms;

namespace Games.Application.HuntWaitingRooms;

public interface IHuntWaitingRoomRepository
{
    Task<HuntWaitingRoom?> GetByHuntIdAsync(Guid huntId);
    Task<List<HuntWaitingRoom>> GetByHuntIdsAsync(List<Guid> huntIds);
    // Every room with a waiter of the tourist, counted or not.
    Task<List<HuntWaitingRoom>> GetWithWaiterAsync(Guid touristId);
    void Add(HuntWaitingRoom room);
}

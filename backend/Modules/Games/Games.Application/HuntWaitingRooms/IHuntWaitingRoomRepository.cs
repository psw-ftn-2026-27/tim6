using Games.Domain.HuntWaitingRooms;

namespace Games.Application.HuntWaitingRooms;

public interface IHuntWaitingRoomRepository
{
    Task<HuntWaitingRoom?> GetByHuntIdAsync(Guid huntId);
    Task<List<HuntWaitingRoom>> GetByHuntIdsAsync(List<Guid> huntIds);
    // Every room with a waiter of the tourist, counted or not.
    Task<List<HuntWaitingRoom>> GetWithWaiterAsync(Guid touristId);
    // Every room with a waiter who is one of the tourists, counted or not.
    Task<List<HuntWaitingRoom>> GetWithAnyWaiterAsync(List<Guid> touristIds);
    void Add(HuntWaitingRoom room);
}

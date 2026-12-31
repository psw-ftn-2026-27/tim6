using Games.Application.HuntWaitingRooms;
using Games.Domain.HuntWaitingRooms;
using Microsoft.EntityFrameworkCore;

namespace Games.Infrastructure.Persistence.HuntWaitingRooms;

internal sealed class HuntWaitingRoomRepository : IHuntWaitingRoomRepository
{
    private readonly GamesDbContext _dbContext;

    public HuntWaitingRoomRepository(GamesDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<HuntWaitingRoom?> GetByHuntIdAsync(Guid huntId)
    {
        return _dbContext.HuntWaitingRooms.FirstOrDefaultAsync(room => room.HuntId == huntId);
    }

    public Task<List<HuntWaitingRoom>> GetByHuntIdsAsync(List<Guid> huntIds)
    {
        return _dbContext.HuntWaitingRooms
            .Where(room => huntIds.Contains(room.HuntId))
            .ToListAsync();
    }

    public Task<List<HuntWaitingRoom>> GetWithWaiterAsync(Guid touristId)
    {
        return _dbContext.HuntWaitingRooms
            .Where(room => room.Waiters.Any(waiter => waiter.TouristId == touristId))
            .ToListAsync();
    }

    public Task<List<HuntWaitingRoom>> GetWithAnyWaiterAsync(List<Guid> touristIds)
    {
        return _dbContext.HuntWaitingRooms
            .Where(room => room.Waiters.Any(waiter => touristIds.Contains(waiter.TouristId)))
            .ToListAsync();
    }

    public void Add(HuntWaitingRoom room)
    {
        _dbContext.HuntWaitingRooms.Add(room);
    }
}

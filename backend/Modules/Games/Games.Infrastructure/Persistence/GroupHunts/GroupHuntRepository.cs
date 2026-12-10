using Games.Application.GroupHunts;
using Games.Domain.GroupHunts;
using Microsoft.EntityFrameworkCore;

namespace Games.Infrastructure.Persistence.GroupHunts;

internal sealed class GroupHuntRepository : IGroupHuntRepository
{
    private readonly GamesDbContext _dbContext;

    public GroupHuntRepository(GamesDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<GroupHunt?> GetByIdAsync(Guid id)
    {
        return _dbContext.GroupHunts.FirstOrDefaultAsync(hunt => hunt.Id == id);
    }

    public void Add(GroupHunt hunt)
    {
        _dbContext.GroupHunts.Add(hunt);
    }

    public void Remove(GroupHunt hunt)
    {
        _dbContext.GroupHunts.Remove(hunt);
    }
}

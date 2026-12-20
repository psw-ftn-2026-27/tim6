using Games.Application.GroupHuntRuns;
using Games.Domain.GroupHuntRuns;
using Microsoft.EntityFrameworkCore;

namespace Games.Infrastructure.Persistence.GroupHuntRuns;

internal sealed class GroupHuntRunRepository : IGroupHuntRunRepository
{
    private readonly GamesDbContext _dbContext;

    public GroupHuntRunRepository(GamesDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<GroupHuntRun?> GetByIdAsync(Guid id)
    {
        return _dbContext.GroupHuntRuns.FirstOrDefaultAsync(run => run.Id == id);
    }

    public void Add(GroupHuntRun run)
    {
        _dbContext.GroupHuntRuns.Add(run);
    }
}

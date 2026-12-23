using Games.Application.GroupHuntRuns;
using Games.Domain.GroupHuntRuns;

namespace Games.Infrastructure.Persistence.GroupHuntRuns;

internal sealed class GroupHuntRunRepository : IGroupHuntRunRepository
{
    private readonly GamesDbContext _dbContext;

    public GroupHuntRunRepository(GamesDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public void Add(GroupHuntRun run)
    {
        _dbContext.GroupHuntRuns.Add(run);
    }
}

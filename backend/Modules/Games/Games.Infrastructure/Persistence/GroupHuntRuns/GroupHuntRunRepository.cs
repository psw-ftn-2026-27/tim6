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

    // A run whose hunt was deleted cannot be played on, so it does not keep its members busy.
    public Task<List<GroupHuntRun>> GetInProgressWithAnyMemberAsync(List<Guid> touristIds)
    {
        return _dbContext.GroupHuntRuns
            .Where(run => run.Status == GroupHuntRunStatus.InProgress
                && run.Members.Any(memberId => touristIds.Contains(memberId))
                && _dbContext.GroupHunts.Any(hunt => hunt.Id == run.HuntId))
            .ToListAsync();
    }

    public void Add(GroupHuntRun run)
    {
        _dbContext.GroupHuntRuns.Add(run);
    }
}

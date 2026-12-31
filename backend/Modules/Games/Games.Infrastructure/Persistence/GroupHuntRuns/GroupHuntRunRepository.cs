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

    public Task<List<GroupHuntRun>> GetInProgressWithAnyMemberAsync(List<Guid> touristIds)
    {
        return _dbContext.GroupHuntRuns
            .Where(run => run.Status == GroupHuntRunStatus.InProgress
                && run.Members.Any(memberId => touristIds.Contains(memberId)))
            .ToListAsync();
    }

    public void Add(GroupHuntRun run)
    {
        _dbContext.GroupHuntRuns.Add(run);
    }
}

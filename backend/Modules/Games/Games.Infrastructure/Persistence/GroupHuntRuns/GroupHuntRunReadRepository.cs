using Games.Application.GroupHuntRuns;
using Games.Application.GroupHuntWaiting;
using Microsoft.EntityFrameworkCore;

namespace Games.Infrastructure.Persistence.GroupHuntRuns;

internal sealed class GroupHuntRunReadRepository : IGroupHuntRunReadRepository
{
    private readonly GamesDbContext _dbContext;

    public GroupHuntRunReadRepository(GamesDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<GroupHuntRunDto?> GetLatestWithMemberAsync(Guid huntId, Guid touristId)
    {
        return _dbContext.GroupHuntRuns
            .AsNoTracking()
            .Where(run => run.HuntId == huntId && run.Members.Contains(touristId))
            .OrderByDescending(run => run.FormedAt)
            .Select(run => new GroupHuntRunDto(run.Id, run.FormedAt, run.Members.ToList()))
            .FirstOrDefaultAsync();
    }
}

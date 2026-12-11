using Games.Application.GamePlans;
using Games.Domain.GamePlans;
using Microsoft.EntityFrameworkCore;

namespace Games.Infrastructure.Persistence.GamePlans;

internal sealed class GamePlanRepository : IGamePlanRepository
{
    private readonly GamesDbContext _dbContext;

    public GamePlanRepository(GamesDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<GamePlan?> GetActiveByExplorerAsync(Guid explorerId)
    {
        return _dbContext.GamePlans
            .FirstOrDefaultAsync(plan => plan.ExplorerId == explorerId && plan.Status == GamePlanStatus.Active);
    }

    public void Add(GamePlan plan)
    {
        _dbContext.GamePlans.Add(plan);
    }
}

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

    public Task<GamePlan?> GetByIdAsync(Guid planId)
    {
        return _dbContext.GamePlans.FirstOrDefaultAsync(plan => plan.Id == planId);
    }

    public Task<GamePlan?> GetActiveByExplorerAsync(Guid explorerId)
    {
        return _dbContext.GamePlans
            .FirstOrDefaultAsync(plan => plan.ExplorerId == explorerId && plan.Status == GamePlanStatus.Active);
    }

    public Task<List<GamePlan>> GetActiveWithChallengeAsync(Guid challengeId)
    {
        return _dbContext.GamePlans
            .Where(plan => plan.Status == GamePlanStatus.Active
                && plan.Steps.Any(step => step.ChallengeId == challengeId))
            .ToListAsync();
    }

    public void Add(GamePlan plan)
    {
        _dbContext.GamePlans.Add(plan);
    }
}

using Games.Application.ExplorerExperiences;
using Games.Application.GamePlanning;
using Games.Application.GamePlans;
using Games.Domain.GamePlans;
using Microsoft.EntityFrameworkCore;
using Shared.Domain;

namespace Games.Infrastructure.Persistence.GamePlans;

internal sealed class GamePlanReadRepository : IGamePlanReadRepository
{
    private readonly GamesDbContext _dbContext;

    public GamePlanReadRepository(GamesDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<PageResult<EndedPlanDto>> GetEndedByExplorerAsync(Guid explorerId, int page, int pageSize)
    {
        var ended = EndedByExplorer(explorerId);

        var totalCount = await ended.CountAsync();
        var items = await ended
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return new PageResult<EndedPlanDto>(items, totalCount);
    }

    public Task<EndedPlanDto?> GetLastEndedByExplorerAsync(Guid explorerId)
    {
        return EndedByExplorer(explorerId).FirstOrDefaultAsync();
    }

    public Task<RecordedXpAwardDto?> GetBonusCompletedByAsync(Guid explorerId, Guid challengeId)
    {
        return _dbContext.GamePlans
            .Where(plan => plan.ExplorerId == explorerId && plan.CompletedByChallengeId == challengeId
                && plan.BonusAward != null)
            .Select(plan => new RecordedXpAwardDto(
                plan.BonusAward!.Amount, plan.BonusAward.TotalBefore, plan.BonusAward.TotalAfter, plan.BonusAward.Coins))
            .FirstOrDefaultAsync();
    }

    // An explorer plays one plan at a time, so the order of starting is also the order of ending.
    private IQueryable<EndedPlanDto> EndedByExplorer(Guid explorerId)
    {
        return _dbContext.GamePlans
            .Where(plan => plan.ExplorerId == explorerId && plan.Status != GamePlanStatus.Active)
            .OrderByDescending(plan => plan.StartedAt)
            .Select(plan => new EndedPlanDto(
                plan.Id,
                plan.Status,
                plan.StartedAt,
                plan.EndedAt,
                plan.SolvedCount,
                plan.TotalCount,
                plan.BonusAward == null ? null : plan.BonusAward.Amount));
    }
}

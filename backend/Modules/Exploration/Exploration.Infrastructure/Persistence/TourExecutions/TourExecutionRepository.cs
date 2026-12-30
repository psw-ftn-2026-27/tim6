using Exploration.Application.TourExecutions;
using Exploration.Domain.TourExecutions;
using Microsoft.EntityFrameworkCore;
using Shared.Domain;

namespace Exploration.Infrastructure.Persistence.TourExecutions;

internal sealed class TourExecutionRepository : ITourExecutionRepository
{
    private readonly ExplorationDbContext _dbContext;

    public TourExecutionRepository(ExplorationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<TourExecution?> GetByIdAsync(Guid id)
    {
        return _dbContext.TourExecutions.FirstOrDefaultAsync(execution => execution.Id == id);
    }

    public Task<TourExecution?> GetActiveByTouristIdAsync(Guid touristId)
    {
        return _dbContext.TourExecutions.FirstOrDefaultAsync(execution =>
            execution.TouristId == touristId && execution.Status == TourExecutionStatus.Active);
    }

    public Task<TourExecution?> GetLatestAsync(Guid touristId, Guid tourId)
    {
        return _dbContext.TourExecutions
            .Where(execution => execution.TouristId == touristId && execution.TourId == tourId)
            .OrderByDescending(execution => execution.StartedAt)
            .FirstOrDefaultAsync();
    }

    public Task<List<TourExecution>> GetAllForTourAsync(Guid touristId, Guid tourId)
    {
        return _dbContext.TourExecutions
            .Where(execution => execution.TouristId == touristId && execution.TourId == tourId)
            .ToListAsync();
    }

    public Task<List<TourExecution>> GetAllByTouristIdAsync(Guid touristId)
    {
        return _dbContext.TourExecutions
            .Where(execution => execution.TouristId == touristId)
            .ToListAsync();
    }

    public async Task<PageResult<TourExecution>> GetPageByTouristIdAsync(Guid touristId, int page, int pageSize)
    {
        var executions = _dbContext.TourExecutions
            .Where(execution => execution.TouristId == touristId)
            .OrderByDescending(execution => execution.StartedAt)
            .ThenBy(execution => execution.Id);

        var totalCount = await executions.CountAsync();
        var items = await executions
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return new PageResult<TourExecution>(items, totalCount);
    }

    public void Add(TourExecution execution)
    {
        _dbContext.TourExecutions.Add(execution);
    }
}

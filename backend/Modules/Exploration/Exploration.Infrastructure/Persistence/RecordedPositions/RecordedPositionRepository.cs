using Exploration.Application.RecordedPositions;
using Exploration.Domain.RecordedPositions;
using Microsoft.EntityFrameworkCore;

namespace Exploration.Infrastructure.Persistence.RecordedPositions;

internal sealed class RecordedPositionRepository : IRecordedPositionRepository
{
    private readonly ExplorationDbContext _dbContext;

    public RecordedPositionRepository(ExplorationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<List<RecordedPosition>> GetByExecutionIdAsync(Guid executionId)
    {
        return _dbContext.RecordedPositions
            .Where(position => position.ExecutionId == executionId)
            .OrderBy(position => position.RecordedAt)
            .ToListAsync();
    }

    public Task<List<RecordedPosition>> GetByExecutionIdsAsync(List<Guid> executionIds)
    {
        return _dbContext.RecordedPositions
            .Where(position => executionIds.Contains(position.ExecutionId))
            .ToListAsync();
    }

    public void Add(RecordedPosition position)
    {
        _dbContext.RecordedPositions.Add(position);
    }
}

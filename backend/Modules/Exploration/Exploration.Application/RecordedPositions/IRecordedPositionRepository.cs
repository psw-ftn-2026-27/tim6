using Exploration.Domain.RecordedPositions;

namespace Exploration.Application.RecordedPositions;

public interface IRecordedPositionRepository
{
    Task<List<RecordedPosition>> GetByExecutionIdAsync(Guid executionId);
    void Add(RecordedPosition position);
}

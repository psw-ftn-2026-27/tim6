using Exploration.Domain.RecordedPositions;

namespace Exploration.Application.RecordedPositions;

public interface IRecordedPositionRepository
{
    Task<List<RecordedPosition>> GetByExecutionIdAsync(Guid executionId);
    Task<List<RecordedPosition>> GetByExecutionIdsAsync(List<Guid> executionIds);
    void Add(RecordedPosition position);
}

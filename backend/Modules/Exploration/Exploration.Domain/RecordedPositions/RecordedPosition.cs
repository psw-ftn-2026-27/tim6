using Exploration.Domain.Tours;
using Shared.Domain;

namespace Exploration.Domain.RecordedPositions;

public sealed class RecordedPosition : AggregateRoot
{
    public Guid ExecutionId { get; private set; }
    public Location Location { get; private set; }
    public DateTime RecordedAt { get; private set; }
    public int Segment { get; private set; }

    private RecordedPosition()
    {
        Location = null!;
    }

    public RecordedPosition(Guid executionId, Location location, DateTime recordedAt, int segment)
        : base(Guid.NewGuid())
    {
        ExecutionId = executionId;
        Location = location;
        RecordedAt = recordedAt;
        Segment = segment;
    }
}

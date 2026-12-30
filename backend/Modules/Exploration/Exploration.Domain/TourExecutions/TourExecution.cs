using Exploration.Domain.Tours;
using Shared.Domain;
using Shared.Domain.Exceptions;

namespace Exploration.Domain.TourExecutions;

public sealed class TourExecution : AggregateRoot
{
    private static readonly TimeSpan ResumeWindow = TimeSpan.FromDays(7);

    private readonly List<CompletedKeyPoint> _completedKeyPoints = [];
    private readonly List<ActivePeriod> _activePeriods = [];

    public Guid TouristId { get; private set; }
    public Guid TourId { get; private set; }
    public TourExecutionStatus Status { get; private set; }
    public Location StartPosition { get; private set; }
    public DateTime StartedAt { get; private set; }
    public DateTime LastActivityAt { get; private set; }
    public DateTime? EndedAt { get; private set; }
    public double CompletionPercentage { get; private set; }
    public IReadOnlyList<CompletedKeyPoint> CompletedKeyPoints => _completedKeyPoints;
    public IReadOnlyList<ActivePeriod> ActivePeriods => _activePeriods;
    // An execution stored before periods were recorded has none and is in its first segment.
    public int CurrentSegment => Math.Max(1, _activePeriods.Count);

    private TourExecution()
    {
        StartPosition = null!;
    }

    public TourExecution(Guid touristId, Guid tourId, Location startPosition)
        : base(Guid.NewGuid())
    {
        var now = DateTime.UtcNow;
        TouristId = touristId;
        TourId = tourId;
        StartPosition = startPosition;
        Status = TourExecutionStatus.Active;
        StartedAt = now;
        LastActivityAt = now;
        _activePeriods.Add(new ActivePeriod(now, null));
    }

    public void RecordActivity()
    {
        EnsureActive();

        LastActivityAt = DateTime.UtcNow;
    }

    public void CompleteKeyPoint(Guid keyPointId, int tourKeyPointCount)
    {
        EnsureActive();
        if (_completedKeyPoints.Any(completed => completed.KeyPointId == keyPointId))
        {
            throw new DomainException("This key point is already completed.");
        }

        _completedKeyPoints.Add(new CompletedKeyPoint(keyPointId, DateTime.UtcNow));
        CompletionPercentage = 100.0 * _completedKeyPoints.Count / tourKeyPointCount;
    }

    public void Complete()
    {
        EnsureActive();

        Status = TourExecutionStatus.Completed;
        End(DateTime.UtcNow);
    }

    public void Abandon()
    {
        EnsureActive();

        Status = TourExecutionStatus.Abandoned;
        End(DateTime.UtcNow);
    }

    public bool CanBeResumed(DateTime now, bool isLatestForTour)
    {
        return Status == TourExecutionStatus.Abandoned
            && isLatestForTour
            && now - LastActivityAt <= ResumeWindow;
    }

    public void Resume(DateTime now, bool isLatestForTour)
    {
        if (!CanBeResumed(now, isLatestForTour))
        {
            throw new DomainException("This tour can no longer be resumed.");
        }

        if (_activePeriods.Count == 0)
        {
            _activePeriods.Add(new ActivePeriod(StartedAt, EndedAt));
        }
        _activePeriods.Add(new ActivePeriod(now, null));
        Status = TourExecutionStatus.Active;
        EndedAt = null;
        LastActivityAt = now;
    }

    public TimeSpan GetDuration(DateTime now)
    {
        // An execution stored before periods were recorded counts as a single one.
        if (_activePeriods.Count == 0)
        {
            return (EndedAt ?? now) - StartedAt;
        }

        var duration = TimeSpan.Zero;
        foreach (var period in _activePeriods)
        {
            duration += (period.End ?? now) - period.Start;
        }
        return duration;
    }

    public KeyPointStatus GetKeyPointStatus(Guid keyPointId, DateTime now, bool isLatestForTour)
    {
        if (_completedKeyPoints.Any(completed => completed.KeyPointId == keyPointId))
        {
            return KeyPointStatus.Reached;
        }

        return Status == TourExecutionStatus.Active || CanBeResumed(now, isLatestForTour)
            ? KeyPointStatus.Remaining
            : KeyPointStatus.Missed;
    }

    private void End(DateTime now)
    {
        EndedAt = now;
        if (_activePeriods.Count > 0)
        {
            _activePeriods[^1] = new ActivePeriod(_activePeriods[^1].Start, now);
        }
    }

    private void EnsureActive()
    {
        if (Status != TourExecutionStatus.Active)
        {
            throw new DomainException("This tour is no longer active");
        }
    }
}

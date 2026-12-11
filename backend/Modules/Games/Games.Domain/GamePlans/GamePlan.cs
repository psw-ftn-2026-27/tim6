using Games.Domain.Challenges;
using Games.Domain.GamePlanning;
using Shared.Domain;
using Shared.Domain.Exceptions;

namespace Games.Domain.GamePlans;

// The challenges an explorer set out to play between two points before a deadline. It knows the
// explorer and the challenges only by their IDs, so which challenges are solved or no longer
// published is not stored but passed in when the progress is asked for.
public sealed class GamePlan : AggregateRoot
{
    private readonly List<PlanStep> _steps = [];

    public Guid ExplorerId { get; private set; }
    public Location Start { get; private set; } = null!;
    public Location End { get; private set; } = null!;
    public DateTime StartedAt { get; private set; }
    public DateTime Deadline { get; private set; }
    public GamePlanStatus Status { get; private set; }
    public IReadOnlyList<PlanStep> Steps => _steps;

    private GamePlan() { }

    public GamePlan(Guid explorerId, PlanRequest request, IReadOnlyList<Guid> challengeIds, DateTime startedAt)
        : base(Guid.NewGuid())
    {
        if (challengeIds.Count == 0)
        {
            throw new DomainException("A plan requires at least one challenge.");
        }

        ExplorerId = explorerId;
        Start = request.Start;
        End = request.End;
        StartedAt = startedAt;
        Deadline = startedAt.AddMinutes(request.AvailableMinutes);
        Status = GamePlanStatus.Active;
        _steps.AddRange(challengeIds.Select((challengeId, index) => new PlanStep(challengeId, index + 1)));
    }

    // A step counts only while its challenge is published (P5), and as solved only when it was
    // solved between the start and the deadline of this plan, in any order (P3, P6).
    public PlanProgress Progress(IReadOnlyCollection<Guid> publishedIds,
        IReadOnlyDictionary<Guid, DateTime> solvedAt)
    {
        var steps = _steps
            .Where(step => publishedIds.Contains(step.ChallengeId))
            .OrderBy(step => step.Position)
            .Select(step => new PlanStepProgress(step.ChallengeId, IsSolvedInPlan(step.ChallengeId, solvedAt)))
            .ToList();

        // The first unsolved challenge in the order of the plan (P4).
        var next = steps.FirstOrDefault(step => !step.IsSolved);

        return new PlanProgress(steps, steps.Count(step => step.IsSolved), steps.Count, next?.ChallengeId);
    }

    // An abandoned plan is never continued (P7).
    public void Abandon()
    {
        if (Status != GamePlanStatus.Active)
        {
            throw new DomainException("Only an active plan can be abandoned.");
        }

        Status = GamePlanStatus.Abandoned;
    }

    private bool IsSolvedInPlan(Guid challengeId, IReadOnlyDictionary<Guid, DateTime> solvedAt)
    {
        return solvedAt.TryGetValue(challengeId, out var solved) && solved > StartedAt && solved < Deadline;
    }
}

using Games.Domain.Challenges;
using Games.Domain.ExplorerExperiences;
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
    // The rest is written when the plan ends; a plan abandoned before outcomes were introduced has no
    // EndedAt.
    public DateTime? EndedAt { get; private set; }
    public int SolvedCount { get; private set; }
    public int TotalCount { get; private set; }
    public XpAward? BonusAward { get; private set; }
    public Guid? CompletedByChallengeId { get; private set; }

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

    // A step counts only while its challenge is published, and as solved only when it was solved
    // between the start and the deadline of this plan, in any order, so a late solving counts for
    // nothing here (P5).
    public PlanProgress Progress(IReadOnlyCollection<Guid> publishedIds,
        IReadOnlyDictionary<Guid, DateTime> solvedAt)
    {
        var steps = _steps
            .Where(step => publishedIds.Contains(step.ChallengeId))
            .OrderBy(step => step.Position)
            .Select(step => new PlanStepProgress(step.ChallengeId, IsSolvedInPlan(step.ChallengeId, solvedAt)))
            .ToList();

        // The first unsolved challenge in the order of the plan.
        var next = steps.FirstOrDefault(step => !step.IsSolved);

        return new PlanProgress(steps, steps.Count(step => step.IsSolved), steps.Count, next?.ChallengeId);
    }

    // Closes the plan when the challenges left in it say so: with none left it is cancelled, and with
    // every one left solved before the deadline it succeeded (P1, P6). Otherwise it stays active.
    public void Settle(IReadOnlyCollection<Guid> publishedIds, IReadOnlyDictionary<Guid, DateTime> solvedAt,
        DateTime now)
    {
        if (Status != GamePlanStatus.Active)
        {
            throw new DomainException("Only an active plan can be settled.");
        }

        var progress = Progress(publishedIds, solvedAt);
        if (progress.TotalCount == 0)
        {
            Close(GamePlanStatus.Cancelled, now, progress);
        }
        else if (progress.SolvedCount == progress.TotalCount && now < Deadline)
        {
            Close(GamePlanStatus.Succeeded, now, progress);
        }
    }

    // The bonus of a plan that succeeded, with the challenge whose solving completed it. Retiring a
    // challenge can also complete a plan, and then there is no such challenge.
    public void RecordBonus(XpAward award, Guid? completedByChallengeId)
    {
        if (Status != GamePlanStatus.Succeeded || BonusAward is not null)
        {
            throw new DomainException("A bonus is recorded only once, for a plan that succeeded.");
        }

        BonusAward = award;
        CompletedByChallengeId = completedByChallengeId;
    }

    // The deadline passed. A plan still active failed at its deadline, whenever this runs (P3); a
    // plan that already ended stays as it is (P4).
    public void Expire(IReadOnlyCollection<Guid> publishedIds, IReadOnlyDictionary<Guid, DateTime> solvedAt)
    {
        if (Status != GamePlanStatus.Active)
        {
            return;
        }

        Close(GamePlanStatus.Failed, Deadline, Progress(publishedIds, solvedAt));
    }

    // An abandoned plan is never continued.
    public void Abandon(DateTime now, IReadOnlyCollection<Guid> publishedIds,
        IReadOnlyDictionary<Guid, DateTime> solvedAt)
    {
        if (Status != GamePlanStatus.Active)
        {
            throw new DomainException("Only an active plan can be abandoned.");
        }

        Close(GamePlanStatus.Abandoned, now, Progress(publishedIds, solvedAt));
    }

    // The counts are written when the plan ends, so its history stays the same after a challenge
    // of it is retired.
    private void Close(GamePlanStatus status, DateTime endedAt, PlanProgress progress)
    {
        Status = status;
        EndedAt = endedAt;
        SolvedCount = progress.SolvedCount;
        TotalCount = progress.TotalCount;
    }

    private bool IsSolvedInPlan(Guid challengeId, IReadOnlyDictionary<Guid, DateTime> solvedAt)
    {
        return solvedAt.TryGetValue(challengeId, out var solved) && solved > StartedAt && solved < Deadline;
    }
}

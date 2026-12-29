using Games.Application.GamePlans;
using Shared.Contracts.Jobs;

namespace Games.Application.GamePlanning;

// Runs at the deadline of a plan, also when the explorer has closed the application (P2, P3).
public sealed class PlanDeadlineJobHandler : IJobHandler
{
    public const string Name = "games.plan-deadline";

    private readonly IGamePlanRepository _planRepository;
    private readonly PlanSuggestionLoader _suggestionLoader;
    private readonly IUnitOfWork _unitOfWork;

    public PlanDeadlineJobHandler(
        IGamePlanRepository planRepository,
        PlanSuggestionLoader suggestionLoader,
        IUnitOfWork unitOfWork)
    {
        _planRepository = planRepository;
        _suggestionLoader = suggestionLoader;
        _unitOfWork = unitOfWork;
    }

    public string JobName => Name;

    // The plan decides whether it is still active, so running the job again changes nothing (P4).
    public async Task HandleAsync(Guid? entityId, DateTime scheduledFor)
    {
        var plan = await _planRepository.GetByIdAsync(entityId!.Value);
        if (plan is null)
        {
            return;
        }

        var publishedIds = await _suggestionLoader.LoadPublishedIdsAsync(plan.ExplorerId);
        var solvedAt = await _suggestionLoader.LoadSolvedAtAsync(plan.ExplorerId);

        plan.Expire(publishedIds, solvedAt);
        await _unitOfWork.SaveChangesAsync();
    }
}

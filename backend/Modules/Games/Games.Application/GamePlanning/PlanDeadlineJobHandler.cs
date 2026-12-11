using Games.Application.ChallengeProgresses;
using Games.Application.GamePlans;
using Shared.Contracts.Jobs;

namespace Games.Application.GamePlanning;

// Runs at the deadline of a plan, also when the explorer has closed the application (P2, P3).
public sealed class PlanDeadlineJobHandler : IJobHandler
{
    public const string Name = "games.plan-deadline";

    private readonly IGamePlanRepository _planRepository;
    private readonly PlanSuggestionLoader _suggestionLoader;
    private readonly IChallengeProgressReadRepository _progressReadRepository;
    private readonly IUnitOfWork _unitOfWork;

    public PlanDeadlineJobHandler(
        IGamePlanRepository planRepository,
        PlanSuggestionLoader suggestionLoader,
        IChallengeProgressReadRepository progressReadRepository,
        IUnitOfWork unitOfWork)
    {
        _planRepository = planRepository;
        _suggestionLoader = suggestionLoader;
        _progressReadRepository = progressReadRepository;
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

        var challengesById = await _suggestionLoader.LoadPublishedAsync(plan.ExplorerId);
        var completed = await _progressReadRepository.GetCompletedChallengesByUsersAsync([plan.ExplorerId]);
        var solvedAt = completed.ToDictionary(challenge => challenge.ChallengeId, challenge => challenge.SolvedAt);

        plan.Expire(challengesById.Keys, solvedAt);
        await _unitOfWork.SaveChangesAsync();
    }
}

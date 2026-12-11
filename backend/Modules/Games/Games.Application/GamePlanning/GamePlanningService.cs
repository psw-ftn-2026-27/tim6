using Games.Application.GamePlans;
using Games.Domain.GamePlans;
using Shared.Contracts.Jobs;
using Shared.Domain.Exceptions;

namespace Games.Application.GamePlanning;

public sealed class GamePlanningService
{
    private readonly IGamePlanRepository _planRepository;
    private readonly PlanSuggestionLoader _suggestionLoader;
    private readonly PlanStarter _planStarter;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IJobScheduler _jobs;

    public GamePlanningService(
        IGamePlanRepository planRepository,
        PlanSuggestionLoader suggestionLoader,
        PlanStarter planStarter,
        IUnitOfWork unitOfWork,
        IJobScheduler jobs)
    {
        _planRepository = planRepository;
        _suggestionLoader = suggestionLoader;
        _planStarter = planStarter;
        _unitOfWork = unitOfWork;
        _jobs = jobs;
    }

    // The suggestion is computed again from what the explorer asked for, so the client cannot
    // choose which challenges the plan holds.
    public async Task<Guid> StartAsync(Guid explorerId, PlanSuggestionQuery query)
    {
        var suggestion = await _suggestionLoader.SuggestAsync(explorerId, query);
        var activePlan = await _planRepository.GetActiveByExplorerAsync(explorerId);

        var plan = _planStarter.Start(
            explorerId,
            activePlan,
            PlanSuggestionLoader.ToRequest(query),
            suggestion.Challenges.Select(challenge => challenge.Id).ToList(),
            DateTime.UtcNow);
        _planRepository.Add(plan);
        await _unitOfWork.SaveChangesAsync();

        // The job is stored apart from the plan, so it is scheduled only once the plan is saved (P2).
        await _jobs.ScheduleAsync(PlanDeadlineJobHandler.Name, plan.Id, plan.Deadline);

        return plan.Id;
    }

    public async Task AbandonAsync(Guid explorerId)
    {
        var plan = await _planRepository.GetActiveByExplorerAsync(explorerId);
        if (plan is null)
        {
            throw new NotFoundException("You have no active plan.");
        }

        var publishedIds = await _suggestionLoader.LoadPublishedIdsAsync(explorerId);
        var solvedAt = await _suggestionLoader.LoadSolvedAtAsync(explorerId);

        plan.Abandon(DateTime.UtcNow, publishedIds, solvedAt);
        await _unitOfWork.SaveChangesAsync();

        await _jobs.CancelAsync(PlanDeadlineJobHandler.Name, plan.Id);
    }
}

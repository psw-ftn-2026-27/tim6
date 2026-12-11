using Games.Application.ChallengeProgresses;
using Games.Application.GamePlans;
using Games.Domain.Challenges;
using Games.Domain.GamePlanning;
using Games.Domain.GamePlans;
using Shared.Contracts.Jobs;
using Shared.Domain.Exceptions;

namespace Games.Application.GamePlanning;

public sealed class GamePlanningService
{
    private readonly IGamePlanRepository _planRepository;
    private readonly PlanSuggestionLoader _suggestionLoader;
    private readonly PlanStarter _planStarter;
    private readonly IChallengeProgressReadRepository _progressReadRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IJobScheduler _jobs;

    public GamePlanningService(
        IGamePlanRepository planRepository,
        PlanSuggestionLoader suggestionLoader,
        PlanStarter planStarter,
        IChallengeProgressReadRepository progressReadRepository,
        IUnitOfWork unitOfWork,
        IJobScheduler jobs)
    {
        _planRepository = planRepository;
        _suggestionLoader = suggestionLoader;
        _planStarter = planStarter;
        _progressReadRepository = progressReadRepository;
        _unitOfWork = unitOfWork;
        _jobs = jobs;
    }

    // The suggestion is computed again from what the explorer asked for, so the client cannot
    // choose which challenges the plan holds.
    public async Task<Guid> StartAsync(Guid explorerId, PlanSuggestionQuery query)
    {
        var suggestion = await _suggestionLoader.SuggestAsync(explorerId, query);
        var activePlan = await _planRepository.GetActiveByExplorerAsync(explorerId);

        var request = new PlanRequest(
            new Location(query.StartLatitude, query.StartLongitude),
            new Location(query.EndLatitude, query.EndLongitude),
            query.AvailableMinutes,
            query.Themes ?? []);

        var plan = _planStarter.Start(
            explorerId,
            activePlan,
            request,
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

        var challengesById = await _suggestionLoader.LoadPublishedAsync(explorerId);
        var completed = await _progressReadRepository.GetCompletedChallengesByUsersAsync([explorerId]);
        var solvedAt = completed.ToDictionary(challenge => challenge.ChallengeId, challenge => challenge.SolvedAt);

        plan.Abandon(DateTime.UtcNow, challengesById.Keys, solvedAt);
        await _unitOfWork.SaveChangesAsync();

        await _jobs.CancelAsync(PlanDeadlineJobHandler.Name, plan.Id);
    }
}

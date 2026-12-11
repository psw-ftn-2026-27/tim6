using Games.Application.GamePlans;
using Games.Domain.Challenges;
using Games.Domain.GamePlanning;
using Games.Domain.GamePlans;
using Shared.Domain.Exceptions;

namespace Games.Application.GamePlanning;

public sealed class GamePlanningService
{
    private readonly IGamePlanRepository _planRepository;
    private readonly PlanSuggestionLoader _suggestionLoader;
    private readonly PlanStarter _planStarter;
    private readonly IUnitOfWork _unitOfWork;

    public GamePlanningService(
        IGamePlanRepository planRepository,
        PlanSuggestionLoader suggestionLoader,
        PlanStarter planStarter,
        IUnitOfWork unitOfWork)
    {
        _planRepository = planRepository;
        _suggestionLoader = suggestionLoader;
        _planStarter = planStarter;
        _unitOfWork = unitOfWork;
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

        return plan.Id;
    }

    public async Task AbandonAsync(Guid explorerId)
    {
        var plan = await _planRepository.GetActiveByExplorerAsync(explorerId);
        if (plan is null)
        {
            throw new NotFoundException("You have no active plan.");
        }

        plan.Abandon();
        await _unitOfWork.SaveChangesAsync();
    }
}

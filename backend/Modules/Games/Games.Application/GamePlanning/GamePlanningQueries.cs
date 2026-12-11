using Games.Application.ChallengeProgresses;
using Games.Application.Challenges;
using Games.Application.GamePlans;
using Games.Domain.GamePlans;

namespace Games.Application.GamePlanning;

public sealed class GamePlanningQueries
{
    private readonly PlanSuggestionLoader _suggestionLoader;
    private readonly IGamePlanRepository _planRepository;
    private readonly IChallengeProgressReadRepository _progressReadRepository;

    public GamePlanningQueries(
        PlanSuggestionLoader suggestionLoader,
        IGamePlanRepository planRepository,
        IChallengeProgressReadRepository progressReadRepository)
    {
        _suggestionLoader = suggestionLoader;
        _planRepository = planRepository;
        _progressReadRepository = progressReadRepository;
    }

    // Nothing is stored, so every request, also after the explorer removes a challenge, plans anew (P7).
    public Task<PlanSuggestionDto> GetPlanSuggestionAsync(Guid explorerId, PlanSuggestionQuery query)
    {
        return _suggestionLoader.SuggestAsync(explorerId, query);
    }

    // Null when the explorer has no active plan.
    public async Task<ActivePlanDto?> GetActivePlanAsync(Guid explorerId)
    {
        var plan = await _planRepository.GetActiveByExplorerAsync(explorerId);
        if (plan is null)
        {
            return null;
        }

        var challengesById = await _suggestionLoader.LoadPublishedAsync(explorerId);
        var completed = await _progressReadRepository.GetCompletedChallengesByUsersAsync([explorerId]);
        var solvedAt = completed.ToDictionary(challenge => challenge.ChallengeId, challenge => challenge.SolvedAt);

        var progress = plan.Progress(challengesById.Keys, solvedAt);

        var steps = progress.Steps
            .Select(step => ToStepDto(step, challengesById[step.ChallengeId]))
            .ToList();

        return new ActivePlanDto(
            plan.Id,
            new LocationDto(plan.Start.Latitude, plan.Start.Longitude),
            new LocationDto(plan.End.Latitude, plan.End.Longitude),
            plan.Deadline,
            steps,
            progress.SolvedCount,
            progress.TotalCount,
            progress.NextChallengeId);
    }

    private static ActivePlanStepDto ToStepDto(PlanStepProgress step, ChallengeForPlanDto challenge)
    {
        return new ActivePlanStepDto(step.ChallengeId, challenge.Kind, challenge.Name, challenge.Location, step.IsSolved);
    }
}

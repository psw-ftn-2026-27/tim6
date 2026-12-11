using Games.Application.ChallengeProgresses;
using Games.Application.ExplorerExperiences;
using Games.Application.GamePlans;
using Games.Domain.ChallengeProgresses;
using Games.Domain.ExplorerExperiences;
using Games.Domain.GamePlanning;
using Games.Domain.GamePlans;

namespace Games.Application.GamePlanning;

// The one place a command settles the active plans its change touches: solving a challenge and
// retiring one both need the same step. It does not save; the caller saves once and then cancels the
// deadline job of every plan this returns, because those plans have ended.
public sealed class ActivePlanSettlement
{
    private readonly IGamePlanRepository _planRepository;
    private readonly PlanSuggestionLoader _suggestionLoader;
    private readonly IChallengeProgressReadRepository _progressReadRepository;
    private readonly ExplorerExperienceLoader _experienceLoader;
    private readonly PlanSettler _planSettler;

    public ActivePlanSettlement(
        IGamePlanRepository planRepository,
        PlanSuggestionLoader suggestionLoader,
        IChallengeProgressReadRepository progressReadRepository,
        ExplorerExperienceLoader experienceLoader,
        PlanSettler planSettler)
    {
        _planRepository = planRepository;
        _suggestionLoader = suggestionLoader;
        _progressReadRepository = progressReadRepository;
        _experienceLoader = experienceLoader;
        _planSettler = planSettler;
    }

    // The result is recorded in the progress but not saved yet, so its solving is added to what is read.
    // The caller passes the experience it already awarded, so the explorer does not get a second one.
    public async Task<List<Guid>> SettleAfterSolvingAsync(ChallengeProgress progress, ExplorerExperience experience)
    {
        var plan = await _planRepository.GetActiveByExplorerAsync(progress.TouristId);
        if (plan is null)
        {
            return [];
        }

        var publishedIds = await LoadPublishedIdsAsync(plan.ExplorerId);
        var solvedAt = await LoadSolvedAtAsync(plan.ExplorerId);
        if (progress.SolvedAt is DateTime solved)
        {
            solvedAt[progress.ChallengeId] = solved;
        }

        _planSettler.Settle(plan, experience, publishedIds, solvedAt, DateTime.UtcNow, progress.ChallengeId);
        return EndedPlanIds([plan]);
    }

    // The challenge is retired but not saved yet, so it is left out of the published ones that are read.
    public async Task<List<Guid>> SettleAfterRetiringAsync(Guid challengeId)
    {
        var plans = await _planRepository.GetActiveWithChallengeAsync(challengeId);
        foreach (var plan in plans)
        {
            var publishedIds = await LoadPublishedIdsAsync(plan.ExplorerId);
            publishedIds.Remove(challengeId);
            var solvedAt = await LoadSolvedAtAsync(plan.ExplorerId);
            var experience = await _experienceLoader.LoadOrStartAsync(plan.ExplorerId);

            _planSettler.Settle(plan, experience, publishedIds, solvedAt, DateTime.UtcNow, null);
        }

        return EndedPlanIds(plans);
    }

    private async Task<HashSet<Guid>> LoadPublishedIdsAsync(Guid explorerId)
    {
        var challengesById = await _suggestionLoader.LoadPublishedAsync(explorerId);
        return [.. challengesById.Keys];
    }

    private async Task<Dictionary<Guid, DateTime>> LoadSolvedAtAsync(Guid explorerId)
    {
        var completed = await _progressReadRepository.GetCompletedChallengesByUsersAsync([explorerId]);
        return completed.ToDictionary(challenge => challenge.ChallengeId, challenge => challenge.SolvedAt);
    }

    private static List<Guid> EndedPlanIds(List<GamePlan> plans)
    {
        return plans
            .Where(plan => plan.Status != GamePlanStatus.Active)
            .Select(plan => plan.Id)
            .ToList();
    }
}

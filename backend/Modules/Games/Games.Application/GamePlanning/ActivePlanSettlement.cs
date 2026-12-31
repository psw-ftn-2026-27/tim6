using Games.Application.CoinAccounts;
using Games.Application.ExplorerExperiences;
using Games.Application.GamePlans;
using Games.Domain.ChallengeProgresses;
using Games.Domain.CoinAccounts;
using Games.Domain.ExplorerExperiences;
using Games.Domain.GamePlanning;
using Games.Domain.GamePlans;
using Shared.Contracts.Jobs;

namespace Games.Application.GamePlanning;

// The one place a command settles the active plans its change touches: solving a challenge and
// retiring one both need the same step. It does not save; the caller saves once and then passes the
// plans this returns to CancelDeadlinesAsync, because those plans have ended.
public sealed class ActivePlanSettlement
{
    private readonly IGamePlanRepository _planRepository;
    private readonly PlanSuggestionLoader _suggestionLoader;
    private readonly ExplorerExperienceLoader _experienceLoader;
    private readonly CoinAccountLoader _accountLoader;
    private readonly PlanSettler _planSettler;
    private readonly IJobScheduler _jobs;

    public ActivePlanSettlement(
        IGamePlanRepository planRepository,
        PlanSuggestionLoader suggestionLoader,
        ExplorerExperienceLoader experienceLoader,
        CoinAccountLoader accountLoader,
        PlanSettler planSettler,
        IJobScheduler jobs)
    {
        _planRepository = planRepository;
        _suggestionLoader = suggestionLoader;
        _experienceLoader = experienceLoader;
        _accountLoader = accountLoader;
        _planSettler = planSettler;
        _jobs = jobs;
    }

    // The result is recorded in the progress but not saved yet, so its solving is added to what is read.
    // The caller passes the experience it already awarded and the coin account that earned with it, so
    // the explorer does not get a second one of either.
    public async Task<List<Guid>> SettleAfterSolvingAsync(ChallengeProgress progress, ExplorerExperience experience,
        CoinAccount account)
    {
        var plan = await _planRepository.GetActiveByExplorerAsync(progress.TouristId);
        if (plan is null)
        {
            return [];
        }

        var publishedIds = await _suggestionLoader.LoadPublishedIdsAsync(plan.ExplorerId);
        var solvedAt = await _suggestionLoader.LoadSolvedAtAsync(plan.ExplorerId);
        if (progress.SolvedAt is DateTime solved)
        {
            solvedAt[progress.ChallengeId] = solved;
        }

        _planSettler.Settle(plan, experience, account, publishedIds, solvedAt, DateTime.UtcNow, progress.ChallengeId);
        return EndedPlanIds([plan]);
    }

    // The challenge is retired but not saved yet, so it is left out of the published ones that are read.
    public async Task<List<Guid>> SettleAfterRetiringAsync(Guid challengeId)
    {
        var plans = await _planRepository.GetActiveWithChallengeAsync(challengeId);
        foreach (var plan in plans)
        {
            var publishedIds = await _suggestionLoader.LoadPublishedIdsAsync(plan.ExplorerId);
            publishedIds.Remove(challengeId);
            var solvedAt = await _suggestionLoader.LoadSolvedAtAsync(plan.ExplorerId);
            var experience = await _experienceLoader.LoadOrStartAsync(plan.ExplorerId);
            var account = await _accountLoader.LoadOrStartAsync(experience);

            _planSettler.Settle(plan, experience, account, publishedIds, solvedAt, DateTime.UtcNow, null);
        }

        return EndedPlanIds(plans);
    }

    // The plans have ended, so their deadline jobs must not run. Called after the save, because the
    // jobs are stored apart from the plans.
    public async Task CancelDeadlinesAsync(List<Guid> endedPlanIds)
    {
        foreach (var planId in endedPlanIds)
        {
            await _jobs.CancelAsync(PlanDeadlineJobHandler.Name, planId);
        }
    }

    private static List<Guid> EndedPlanIds(List<GamePlan> plans)
    {
        return plans
            .Where(plan => plan.Status != GamePlanStatus.Active)
            .Select(plan => plan.Id)
            .ToList();
    }
}

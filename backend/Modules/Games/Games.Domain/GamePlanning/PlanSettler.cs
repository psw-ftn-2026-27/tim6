using Games.Domain.CoinAccounts;
using Games.Domain.ExplorerExperiences;
using Games.Domain.GamePlans;

namespace Games.Domain.GamePlanning;

// A plan that succeeds raises the explorer's total XP by a bonus, which also brings coins, so the rule
// spans the plan, the explorer's experience and their coin account and lives here (P1). Only an active
// plan can be settled, so the bonus is awarded at most once per plan (P7).
public sealed class PlanSettler
{
    public const int BonusXp = 20;

    // The solved challenge is missing when retiring a challenge settles the plan.
    public void Settle(GamePlan plan, ExplorerExperience experience, CoinAccount account,
        IReadOnlyCollection<Guid> publishedIds, IReadOnlyDictionary<Guid, DateTime> solvedAt, DateTime now,
        Guid? solvedChallengeId)
    {
        plan.Settle(publishedIds, solvedAt, now);
        if (plan.Status != GamePlanStatus.Succeeded)
        {
            return;
        }

        var award = experience.Award(BonusXp);
        plan.RecordBonus(award, solvedChallengeId);
        account.Earn(award, new CoinReason(CoinReasonKind.Plan, null), now);
    }
}

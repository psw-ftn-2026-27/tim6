using Games.Domain.ExplorerExperiences;
using Games.Domain.GamePlans;

namespace Games.Domain.GamePlanning;

// A plan that succeeds raises the explorer's total XP by a bonus, so the rule spans the plan and the
// explorer's experience and lives here (P1). Only an active plan can be settled, so the bonus is
// awarded at most once per plan (P7).
public sealed class PlanSettler
{
    public const int BonusXp = 20;

    // The solved challenge is missing when retiring a challenge settles the plan.
    public void Settle(GamePlan plan, ExplorerExperience experience, IReadOnlyCollection<Guid> publishedIds,
        IReadOnlyDictionary<Guid, DateTime> solvedAt, DateTime now, Guid? solvedChallengeId)
    {
        plan.Settle(publishedIds, solvedAt, now);
        if (plan.Status != GamePlanStatus.Succeeded)
        {
            return;
        }

        var award = experience.Award(BonusXp);
        plan.RecordBonus(award, solvedChallengeId);
    }
}

using Games.Domain.ChallengeProgresses;

namespace Games.Domain.ExplorerExperiences;

// The total XP grows by exactly what the progress on a challenge awards, so the rule spans the
// two aggregates and lives here (P1 to P4).
public sealed class ExperienceAwarding
{
    public XpAward Award(ChallengeProgress progress, ExplorerExperience experience, int xp, bool solves,
        DateTime moment)
    {
        var awardedXp = progress.RecordResult(xp, solves, moment);
        var award = experience.Award(awardedXp);
        progress.RecordAward(award);
        return award;
    }
}

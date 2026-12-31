using Games.Domain.ChallengeProgresses;
using Games.Domain.CoinAccounts;

namespace Games.Domain.ExplorerExperiences;

// The total XP grows by exactly what the progress on a challenge awards, and the coins by what that
// same award brings, so the rule spans the three aggregates and lives here (P1 to P4). The name of the
// challenge goes to the coin history.
public sealed class ExperienceAwarding
{
    public XpAward Award(ChallengeProgress progress, ExplorerExperience experience, CoinAccount account,
        string challengeName, int xp, bool solves, DateTime moment)
    {
        var awardedXp = progress.RecordResult(xp, solves, moment);
        var award = experience.Award(awardedXp);
        progress.RecordAward(award);
        account.Earn(award, new CoinReason(CoinReasonKind.Challenge, challengeName), moment);
        return award;
    }
}

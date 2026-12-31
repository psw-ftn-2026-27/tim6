using Games.Domain.ChallengeProgresses;
using Games.Domain.Challenges;
using Games.Domain.CoinAccounts;
using Games.Domain.ExplorerExperiences;
using Games.Domain.GroupHunts;

namespace Games.Domain.GroupHuntRuns;

// Completing a group hunt spans the run and the progress, experience and coin account of every member,
// so the rule that rewards them lives here and not in one of those aggregates (P9).
public sealed class GroupHuntPlay
{
    private readonly ExperienceAwarding _experienceAwarding;

    public GroupHuntPlay(ExperienceAwarding experienceAwarding)
    {
        _experienceAwarding = experienceAwarding;
    }

    // The progresses, experiences and accounts hold one of each for every member of the run. A member
    // who already solved the hunt with another group is skipped: they keep that result and get no XP
    // and no coins now, while the rest of the group is still rewarded (P9).
    public CheckInResult CheckIn(GroupHuntRun run, GroupHunt hunt, IReadOnlyList<ChallengeProgress> memberProgresses,
        IReadOnlyList<ExplorerExperience> memberExperiences, IReadOnlyList<CoinAccount> memberAccounts,
        CheckInRequest request, Random random)
    {
        var result = run.CheckIn(request, hunt, random);
        if (result != CheckInResult.HuntCompleted)
        {
            return result;
        }

        foreach (var member in run.Members)
        {
            var progress = memberProgresses.Single(progress => progress.TouristId == member);
            if (progress.IsSolved())
            {
                continue;
            }
            var experience = memberExperiences.Single(experience => experience.TouristId == member);
            var account = memberAccounts.Single(account => account.TouristId == member);
            _experienceAwarding.Award(progress, experience, account, hunt.Name, hunt.Xp, true, request.Moment);
        }
        return result;
    }
}

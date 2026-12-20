using Games.Domain.ChallengeProgresses;
using Games.Domain.Challenges;
using Games.Domain.ExplorerExperiences;
using Games.Domain.GroupHunts;

namespace Games.Domain.GroupHuntRuns;

// Completing a group hunt spans the run and the progress and experience of every member, so the
// rule that rewards them lives here and not in one of those aggregates (P9).
public sealed class GroupHuntPlay
{
    private readonly ExperienceAwarding _experienceAwarding;

    public GroupHuntPlay(ExperienceAwarding experienceAwarding)
    {
        _experienceAwarding = experienceAwarding;
    }

    // The progresses and experiences hold one of each for every member of the run.
    public CheckInResult CheckIn(GroupHuntRun run, GroupHunt hunt, IReadOnlyList<ChallengeProgress> memberProgresses,
        IReadOnlyList<ExplorerExperience> memberExperiences, Guid touristId, Location position, DateTime now,
        Random random)
    {
        var result = run.CheckIn(touristId, position, now, hunt, random);
        if (result != CheckInResult.HuntCompleted)
        {
            return result;
        }

        foreach (var member in run.Members)
        {
            var progress = memberProgresses.Single(progress => progress.TouristId == member);
            var experience = memberExperiences.Single(experience => experience.TouristId == member);
            _experienceAwarding.Award(progress, experience, hunt.Xp, true, now);
        }
        return result;
    }
}

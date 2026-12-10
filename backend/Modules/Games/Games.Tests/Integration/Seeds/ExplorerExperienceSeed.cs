using Games.Domain.ExplorerExperiences;

namespace Games.Tests.Integration.Seeds;

internal static class ExplorerExperienceSeed
{
    // The well-known explorers have earned XP only before levels were introduced, so they have no
    // recorded total XP; this explorer has earned all of it since.
    public static readonly Guid ExplorerWithRecordedTotalXp = Guid.Parse("00000000-0000-0000-0000-000000000004");

    public static readonly ExplorerExperience ExperienceOfExplorerWithRecordedTotalXp;

    // The awards the explorer got, in order, recorded in their quiz attempt and progresses: the quiz
    // leaves them at Level 1, the location challenge raises them to Level 2 and the social one does not.
    public static readonly XpAward FortressGatesAward;
    public static readonly XpAward SquareStatuesAward;
    public static readonly XpAward RiversidePicnicAward;

    static ExplorerExperienceSeed()
    {
        ExperienceOfExplorerWithRecordedTotalXp = new(ExplorerWithRecordedTotalXp, 0);
        FortressGatesAward = ExperienceOfExplorerWithRecordedTotalXp.Award(50);
        SquareStatuesAward = ExperienceOfExplorerWithRecordedTotalXp.Award(LocationChallengeSeed.PublishedSquareStatues.Xp);
        RiversidePicnicAward = ExperienceOfExplorerWithRecordedTotalXp.Award(SocialChallengeSeed.PublishedRiversidePicnic.Xp);
    }

    public static ExplorerExperience[] All => [ExperienceOfExplorerWithRecordedTotalXp];
}

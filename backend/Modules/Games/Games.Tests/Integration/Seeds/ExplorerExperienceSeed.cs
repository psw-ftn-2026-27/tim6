using Games.Domain.ExplorerExperiences;

namespace Games.Tests.Integration.Seeds;

internal static class ExplorerExperienceSeed
{
    // The well-known explorers have earned XP only before levels were introduced, so they have no
    // recorded total XP; this explorer has earned all of it since.
    public static readonly Guid ExplorerWithRecordedTotalXp = Guid.Parse("00000000-0000-0000-0000-000000000004");

    // Explorers who suggest hidden spots, one at the highest level and one just below it.
    public static readonly Guid ExplorerAtLevelTen = Guid.Parse("00000000-0000-0000-0000-000000000005");
    public static readonly Guid ExplorerAtLevelNine = Guid.Parse("00000000-0000-0000-0000-000000000006");

    // The members of GroupHuntRunSeed.CityCenterGroupThatCompletedTheHunt: one was rewarded by that
    // group, the other had solved the hunt earlier with another group.
    public static readonly Guid ExplorerRewardedByCityCenterGroup = Guid.Parse("00000000-0000-0000-0000-000000000304");
    public static readonly Guid ExplorerWhoSolvedCityCenterEarlier = Guid.Parse("00000000-0000-0000-0000-000000000305");

    // A member of GroupHuntRunSeed.FortressGateGroupWaitingAtLastStation who had solved the hunt
    // earlier with another group.
    public static readonly Guid ExplorerWhoSolvedFortressGateHuntEarlier = Guid.Parse("00000000-0000-0000-0000-000000000308");

    // Explorers who spent coins on the episodes of the published painter story: one has only its last
    // episode left to solve, the other finished it.
    public static readonly Guid ExplorerAtLastEpisodeOfPainter = Guid.Parse("00000000-0000-0000-0000-000000000401");
    public static readonly Guid ExplorerWhoFinishedPainter = Guid.Parse("00000000-0000-0000-0000-000000000402");

    public static readonly ExplorerExperience ExperienceOfExplorerWithRecordedTotalXp;
    public static readonly ExplorerExperience ExperienceOfExplorerAtLevelTen;
    public static readonly ExplorerExperience ExperienceOfExplorerAtLevelNine;
    public static readonly ExplorerExperience ExperienceOfExplorerRewardedByCityCenterGroup;
    public static readonly ExplorerExperience ExperienceOfExplorerWhoSolvedCityCenterEarlier;
    public static readonly ExplorerExperience ExperienceOfExplorerWhoSolvedFortressGateHuntEarlier;
    public static readonly ExplorerExperience ExperienceOfExplorerAtLastEpisodeOfPainter;
    public static readonly ExplorerExperience ExperienceOfExplorerWhoFinishedPainter;

    // The awards for the city center group hunt, recorded in the two members' progresses.
    public static readonly XpAward CityCenterGroupAward;
    public static readonly XpAward CityCenterEarlierAward;

    // The award for the fortress gate group hunt, recorded in the progress of the member who solved it earlier.
    public static readonly XpAward FortressGateHuntEarlierAward;

    // The award for the finished painter story, recorded in the explorer's play of it.
    public static readonly XpAward FinishedPainterAward;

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

        ExperienceOfExplorerAtLevelTen = new(ExplorerAtLevelTen, 3300);
        ExperienceOfExplorerAtLevelNine = new(ExplorerAtLevelNine, 2600);

        ExperienceOfExplorerRewardedByCityCenterGroup = new(ExplorerRewardedByCityCenterGroup, 0);
        CityCenterGroupAward = ExperienceOfExplorerRewardedByCityCenterGroup.Award(GroupHuntSeed.PublishedCityCenter.Xp);

        ExperienceOfExplorerWhoSolvedCityCenterEarlier = new(ExplorerWhoSolvedCityCenterEarlier, 0);
        CityCenterEarlierAward = ExperienceOfExplorerWhoSolvedCityCenterEarlier.Award(GroupHuntSeed.PublishedCityCenter.Xp);

        ExperienceOfExplorerWhoSolvedFortressGateHuntEarlier = new(ExplorerWhoSolvedFortressGateHuntEarlier, 0);
        FortressGateHuntEarlierAward = ExperienceOfExplorerWhoSolvedFortressGateHuntEarlier.Award(GroupHuntSeed.PublishedFortressGateForUpToFour.Xp);

        ExperienceOfExplorerAtLastEpisodeOfPainter = new(ExplorerAtLastEpisodeOfPainter, 120);

        ExperienceOfExplorerWhoFinishedPainter = new(ExplorerWhoFinishedPainter, 60);
        FinishedPainterAward = ExperienceOfExplorerWhoFinishedPainter.AwardWithoutCoins(StorySeed.PublishedPainter.Xp);
    }

    public static ExplorerExperience[] All =>
        [ExperienceOfExplorerWithRecordedTotalXp, ExperienceOfExplorerAtLevelTen, ExperienceOfExplorerAtLevelNine,
        ExperienceOfExplorerRewardedByCityCenterGroup, ExperienceOfExplorerWhoSolvedCityCenterEarlier,
        ExperienceOfExplorerWhoSolvedFortressGateHuntEarlier, ExperienceOfExplorerAtLastEpisodeOfPainter,
        ExperienceOfExplorerWhoFinishedPainter];
}

using Games.Domain.ChallengeProgresses;
using Shared.Tests;

namespace Games.Tests.Integration.Seeds;

internal static class ChallengeProgressSeed
{
    // An explorer who reached level 10 only before levels were introduced, so they have no recorded total XP.
    public static readonly Guid ExplorerAtLevelTenWithoutRecordedTotalXp = Guid.Parse("00000000-0000-0000-0000-000000000007");

    public static readonly ChallengeProgress ExplorerHalfwayThroughFortressGates;
    public static readonly ChallengeProgress ExplorerSolvedMuseumStreet;
    public static readonly ChallengeProgress ExplorerSolvedRiversidePicnic;
    public static readonly ChallengeProgress ExplorerSolvedSquareStatues;
    public static readonly ChallengeProgress SecondExplorerSolvedArchivedFortressLegends;
    public static readonly ChallengeProgress SecondExplorerSolvedDeletedChallenge;
    public static readonly ChallengeProgress ExplorerWithRecordedTotalXpSolvedSquareStatues;
    public static readonly ChallengeProgress ExplorerWithRecordedTotalXpHalfwayThroughFortressGates;
    public static readonly ChallengeProgress ExplorerWithRecordedTotalXpSolvedRiversidePicnic;
    public static readonly ChallengeProgress ExplorerScoredNothingOnCathedralSquare;
    public static readonly ChallengeProgress ExplorerHalfwayThroughRetiredRiversideParks;
    public static readonly ChallengeProgress ExplorerHalfwayThroughArchivedWinterFair;
    public static readonly ChallengeProgress SecondExplorerHalfwayThroughSynagogueYard;
    public static readonly ChallengeProgress ExplorerAtLevelTenWithoutRecordedTotalXpSolvedDeletedChallenge;
    public static readonly ChallengeProgress ExplorerOneQuizFromFinishingAPlanSolvedMuseumStreet;
    public static readonly ChallengeProgress ExplorerRewardedByCityCenterGroupSolvedCityCenter;
    public static readonly ChallengeProgress ExplorerWhoSolvedCityCenterEarlierSolvedCityCenter;
    public static readonly ChallengeProgress ExplorerWhoSolvedFortressGateHuntEarlierSolvedFortressGateHunt;

    static ChallengeProgressSeed()
    {
        ExplorerHalfwayThroughFortressGates = new(QuizSeed.PublishedFortressGates.Id, WellKnownUsers.Explorer);
        ExplorerHalfwayThroughFortressGates.RecordResult(50, false, new DateTime(2026, 11, 1, 10, 0, 0, DateTimeKind.Utc));

        ExplorerSolvedMuseumStreet = new(QuizSeed.PublishedMuseumStreet.Id, WellKnownUsers.Explorer);
        ExplorerSolvedMuseumStreet.RecordResult(70, true, new DateTime(2026, 11, 2, 10, 0, 0, DateTimeKind.Utc));

        ExplorerSolvedRiversidePicnic = new(SocialChallengeSeed.PublishedRiversidePicnic.Id, WellKnownUsers.Explorer);
        ExplorerSolvedRiversidePicnic.RecordResult(SocialChallengeSeed.PublishedRiversidePicnic.Xp, true, new DateTime(2026, 11, 3, 12, 30, 0, DateTimeKind.Utc));

        // Goes with the explorer's completed attempt in LocationChallengeAttemptSeed.
        ExplorerSolvedSquareStatues = new(LocationChallengeSeed.PublishedSquareStatues.Id, WellKnownUsers.Explorer);
        ExplorerSolvedSquareStatues.RecordResult(LocationChallengeSeed.PublishedSquareStatues.Xp, true, new DateTime(2026, 11, 3, 10, 0, 0, DateTimeKind.Utc));

        // The quiz was archived after the second explorer solved it.
        SecondExplorerSolvedArchivedFortressLegends = new(QuizSeed.ArchivedFortressLegends.Id, WellKnownUsers.SecondExplorer);
        SecondExplorerSolvedArchivedFortressLegends.RecordResult(QuizSeed.ArchivedFortressLegends.Xp, true, new DateTime(2026, 10, 20, 9, 15, 0, DateTimeKind.Utc));

        // The challenge was deleted after the second explorer solved it, so no challenge has this ID.
        SecondExplorerSolvedDeletedChallenge = new(Guid.NewGuid(), WellKnownUsers.SecondExplorer);
        SecondExplorerSolvedDeletedChallenge.RecordResult(90, true, new DateTime(2026, 10, 25, 16, 45, 0, DateTimeKind.Utc));

        // Each award is the one ExplorerExperienceSeed recorded for the same challenge.
        ExplorerWithRecordedTotalXpHalfwayThroughFortressGates = new(QuizSeed.PublishedFortressGates.Id, ExplorerExperienceSeed.ExplorerWithRecordedTotalXp);
        ExplorerWithRecordedTotalXpHalfwayThroughFortressGates.RecordResult(50, false, new DateTime(2026, 11, 4, 10, 0, 0, DateTimeKind.Utc));
        ExplorerWithRecordedTotalXpHalfwayThroughFortressGates.RecordAward(ExplorerExperienceSeed.FortressGatesAward);

        ExplorerWithRecordedTotalXpSolvedSquareStatues = new(LocationChallengeSeed.PublishedSquareStatues.Id, ExplorerExperienceSeed.ExplorerWithRecordedTotalXp);
        ExplorerWithRecordedTotalXpSolvedSquareStatues.RecordResult(LocationChallengeSeed.PublishedSquareStatues.Xp, true, new DateTime(2026, 11, 5, 10, 0, 0, DateTimeKind.Utc));
        ExplorerWithRecordedTotalXpSolvedSquareStatues.RecordAward(ExplorerExperienceSeed.SquareStatuesAward);

        ExplorerWithRecordedTotalXpSolvedRiversidePicnic = new(SocialChallengeSeed.PublishedRiversidePicnic.Id, ExplorerExperienceSeed.ExplorerWithRecordedTotalXp);
        ExplorerWithRecordedTotalXpSolvedRiversidePicnic.RecordResult(SocialChallengeSeed.PublishedRiversidePicnic.Xp, true, new DateTime(2026, 11, 6, 12, 30, 0, DateTimeKind.Utc));
        ExplorerWithRecordedTotalXpSolvedRiversidePicnic.RecordAward(ExplorerExperienceSeed.RiversidePicnicAward);

        // The explorer answered every question wrong, so the progress exists with no XP.
        ExplorerScoredNothingOnCathedralSquare = new(QuizSeed.PublishedCathedralSquare.Id, WellKnownUsers.Explorer);
        ExplorerScoredNothingOnCathedralSquare.RecordResult(0, false, new DateTime(2026, 11, 7, 10, 0, 0, DateTimeKind.Utc));

        // The quiz was retired after the explorer submitted it.
        ExplorerHalfwayThroughRetiredRiversideParks = new(QuizSeed.RetiredRiversideParks.Id, WellKnownUsers.Explorer);
        ExplorerHalfwayThroughRetiredRiversideParks.RecordResult(20, false, new DateTime(2026, 10, 10, 10, 0, 0, DateTimeKind.Utc));

        // The quiz was archived after the explorer submitted it.
        ExplorerHalfwayThroughArchivedWinterFair = new(QuizSeed.ArchivedWinterFair.Id, WellKnownUsers.Explorer);
        ExplorerHalfwayThroughArchivedWinterFair.RecordResult(30, false, new DateTime(2026, 10, 12, 10, 0, 0, DateTimeKind.Utc));

        SecondExplorerHalfwayThroughSynagogueYard = new(QuizSeed.PublishedSynagogueYard.Id, WellKnownUsers.SecondExplorer);
        SecondExplorerHalfwayThroughSynagogueYard.RecordResult(40, false, new DateTime(2026, 11, 8, 10, 0, 0, DateTimeKind.Utc));

        // The challenge was deleted after the explorer solved it; its XP alone reaches level 10.
        ExplorerAtLevelTenWithoutRecordedTotalXpSolvedDeletedChallenge = new(Guid.NewGuid(), ExplorerAtLevelTenWithoutRecordedTotalXp);
        ExplorerAtLevelTenWithoutRecordedTotalXpSolvedDeletedChallenge.RecordResult(3200, true, new DateTime(2026, 10, 5, 10, 0, 0, DateTimeKind.Utc));

        // Solved within GamePlanSeed.ActivePlanOneQuizFromFinishing, which started ten minutes ago.
        ExplorerOneQuizFromFinishingAPlanSolvedMuseumStreet = new(QuizSeed.PublishedMuseumStreet.Id, GamePlanSeed.ExplorerOneQuizFromFinishingAPlan);
        ExplorerOneQuizFromFinishingAPlanSolvedMuseumStreet.RecordResult(QuizSeed.PublishedMuseumStreet.Xp, true, DateTime.UtcNow.AddMinutes(-5));

        // Solved when GroupHuntRunSeed.CityCenterGroupThatCompletedTheHunt completed, with the award
        // ExplorerExperienceSeed recorded for it.
        var cityCenter = GroupHuntSeed.PublishedCityCenter;
        ExplorerRewardedByCityCenterGroupSolvedCityCenter = new(cityCenter.Id, ExplorerExperienceSeed.ExplorerRewardedByCityCenterGroup);
        ExplorerRewardedByCityCenterGroupSolvedCityCenter.RecordResult(cityCenter.Xp, true,
            GroupHuntRunSeed.CityCenterGroupThatCompletedTheHunt.CompletedAt!.Value);
        ExplorerRewardedByCityCenterGroupSolvedCityCenter.RecordAward(ExplorerExperienceSeed.CityCenterGroupAward);

        // Solved with another group before that group formed, so that group gave no XP.
        ExplorerWhoSolvedCityCenterEarlierSolvedCityCenter = new(cityCenter.Id, ExplorerExperienceSeed.ExplorerWhoSolvedCityCenterEarlier);
        ExplorerWhoSolvedCityCenterEarlierSolvedCityCenter.RecordResult(cityCenter.Xp, true,
            new DateTime(2026, 11, 20, 10, 0, 0, DateTimeKind.Utc));
        ExplorerWhoSolvedCityCenterEarlierSolvedCityCenter.RecordAward(ExplorerExperienceSeed.CityCenterEarlierAward);

        // Solved with another group before GroupHuntRunSeed.FortressGateGroupWaitingAtLastStation formed.
        var fortressGateHunt = GroupHuntSeed.PublishedFortressGateForUpToFour;
        ExplorerWhoSolvedFortressGateHuntEarlierSolvedFortressGateHunt = new(fortressGateHunt.Id, ExplorerExperienceSeed.ExplorerWhoSolvedFortressGateHuntEarlier);
        ExplorerWhoSolvedFortressGateHuntEarlierSolvedFortressGateHunt.RecordResult(fortressGateHunt.Xp, true,
            new DateTime(2026, 11, 21, 10, 0, 0, DateTimeKind.Utc));
        ExplorerWhoSolvedFortressGateHuntEarlierSolvedFortressGateHunt.RecordAward(ExplorerExperienceSeed.FortressGateHuntEarlierAward);
    }

    public static ChallengeProgress[] All =>
        [ExplorerHalfwayThroughFortressGates, ExplorerSolvedMuseumStreet, ExplorerSolvedRiversidePicnic, ExplorerSolvedSquareStatues,
        SecondExplorerSolvedArchivedFortressLegends, SecondExplorerSolvedDeletedChallenge, ExplorerWithRecordedTotalXpHalfwayThroughFortressGates,
        ExplorerWithRecordedTotalXpSolvedSquareStatues, ExplorerWithRecordedTotalXpSolvedRiversidePicnic, ExplorerScoredNothingOnCathedralSquare,
        ExplorerHalfwayThroughRetiredRiversideParks, ExplorerHalfwayThroughArchivedWinterFair, SecondExplorerHalfwayThroughSynagogueYard,
        ExplorerAtLevelTenWithoutRecordedTotalXpSolvedDeletedChallenge, ExplorerOneQuizFromFinishingAPlanSolvedMuseumStreet,
        ExplorerRewardedByCityCenterGroupSolvedCityCenter, ExplorerWhoSolvedCityCenterEarlierSolvedCityCenter,
        ExplorerWhoSolvedFortressGateHuntEarlierSolvedFortressGateHunt];
}

using Games.Domain.CoinAccounts;

namespace Games.Tests.Integration.Seeds;

internal static class CoinAccountSeed
{
    // The explorer earned the XP of the fortress gates quiz before coins were introduced and the rest
    // since, so the balance equals their recorded total XP. The changes are recorded oldest first.
    public static readonly CoinAccount AccountOfExplorerWithRecordedTotalXp;

    public static readonly CoinAccount AccountOfExplorerWhoSolvedFortressGateHuntEarlier;

    // Both paid for the second and the third episode of the painter story.
    public static readonly CoinAccount AccountOfExplorerAtLastEpisodeOfPainter;
    public static readonly CoinAccount AccountOfExplorerWhoFinishedPainter;

    static CoinAccountSeed()
    {
        AccountOfExplorerWithRecordedTotalXp = new(ExplorerExperienceSeed.ExplorerWithRecordedTotalXp,
            ExplorerExperienceSeed.FortressGatesAward.TotalAfter);
        AccountOfExplorerWithRecordedTotalXp.Earn(ExplorerExperienceSeed.SquareStatuesAward,
            new CoinReason(CoinReasonKind.Challenge, LocationChallengeSeed.PublishedSquareStatues.Name),
            new DateTime(2026, 11, 5, 10, 0, 0, DateTimeKind.Utc));
        AccountOfExplorerWithRecordedTotalXp.Earn(ExplorerExperienceSeed.RiversidePicnicAward,
            new CoinReason(CoinReasonKind.Challenge, SocialChallengeSeed.PublishedRiversidePicnic.Name),
            new DateTime(2026, 11, 6, 12, 30, 0, DateTimeKind.Utc));

        AccountOfExplorerWhoSolvedFortressGateHuntEarlier = new(ExplorerExperienceSeed.ExplorerWhoSolvedFortressGateHuntEarlier, 0);
        AccountOfExplorerWhoSolvedFortressGateHuntEarlier.Earn(ExplorerExperienceSeed.FortressGateHuntEarlierAward,
            new CoinReason(CoinReasonKind.Challenge, GroupHuntSeed.PublishedFortressGateForUpToFour.Name),
            new DateTime(2026, 11, 21, 10, 0, 0, DateTimeKind.Utc));

        AccountOfExplorerAtLastEpisodeOfPainter = new(ExplorerExperienceSeed.ExplorerAtLastEpisodeOfPainter,
            ExplorerExperienceSeed.ExperienceOfExplorerAtLastEpisodeOfPainter.TotalXp);
        AccountOfExplorerAtLastEpisodeOfPainter.Spend(StorySeed.PublishedPainter.Episodes[1].Content.Price!.Value,
            new CoinReason(CoinReasonKind.UnlockedEpisode, "Slikar bez potpisa: Skica"),
            new DateTime(2026, 11, 20, 10, 0, 0, DateTimeKind.Utc));
        AccountOfExplorerAtLastEpisodeOfPainter.Spend(StorySeed.PublishedPainter.Episodes[2].Content.Price!.Value,
            new CoinReason(CoinReasonKind.UnlockedEpisode, "Slikar bez potpisa: Potpis"),
            new DateTime(2026, 11, 21, 10, 0, 0, DateTimeKind.Utc));

        AccountOfExplorerWhoFinishedPainter = new(ExplorerExperienceSeed.ExplorerWhoFinishedPainter,
            ExplorerExperienceSeed.FinishedPainterAward.TotalBefore);
        AccountOfExplorerWhoFinishedPainter.Spend(StorySeed.PublishedPainter.Episodes[1].Content.Price!.Value,
            new CoinReason(CoinReasonKind.UnlockedEpisode, "Slikar bez potpisa: Skica"),
            new DateTime(2026, 11, 20, 10, 0, 0, DateTimeKind.Utc));
        AccountOfExplorerWhoFinishedPainter.Spend(StorySeed.PublishedPainter.Episodes[2].Content.Price!.Value,
            new CoinReason(CoinReasonKind.UnlockedEpisode, "Slikar bez potpisa: Potpis"),
            new DateTime(2026, 11, 21, 10, 0, 0, DateTimeKind.Utc));
    }

    public static CoinAccount[] All =>
        [AccountOfExplorerWithRecordedTotalXp, AccountOfExplorerWhoSolvedFortressGateHuntEarlier,
        AccountOfExplorerAtLastEpisodeOfPainter, AccountOfExplorerWhoFinishedPainter];
}

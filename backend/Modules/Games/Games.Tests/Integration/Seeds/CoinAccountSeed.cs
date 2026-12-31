using Games.Domain.CoinAccounts;

namespace Games.Tests.Integration.Seeds;

internal static class CoinAccountSeed
{
    // The explorer earned the XP of the fortress gates quiz before coins were introduced and the rest
    // since, so the balance equals their recorded total XP. The changes are recorded oldest first.
    public static readonly CoinAccount AccountOfExplorerWithRecordedTotalXp;

    public static readonly CoinAccount AccountOfExplorerWhoSolvedFortressGateHuntEarlier;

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
    }

    public static CoinAccount[] All =>
        [AccountOfExplorerWithRecordedTotalXp, AccountOfExplorerWhoSolvedFortressGateHuntEarlier];
}

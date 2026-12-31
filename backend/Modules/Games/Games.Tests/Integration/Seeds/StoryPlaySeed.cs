using Games.Domain.StoryPlays;
using Shared.Tests;

namespace Games.Tests.Integration.Seeds;

internal static class StoryPlaySeed
{
    // The first episode of each is solved and the second is released, so it can be unlocked. The first
    // explorer has a coin account and the other earned XP before coins and levels, so has none.
    public static readonly StoryPlay PainterReadyToUnlockSecondEpisode;
    public static readonly StoryPlay PainterReadyToUnlockSecondEpisodeWithoutCoinAccount;

    public static readonly StoryPlay PainterWithLastEpisodeUnlocked;
    public static readonly StoryPlay FinishedPainter;

    // Started before the stories were retired and archived; only the first episode is unlocked.
    public static readonly StoryPlay SecondExplorersRetiredMusician;
    public static readonly StoryPlay ExplorersArchivedGardener;

    static StoryPlaySeed()
    {
        var painter = StorySeed.PublishedPainter;

        PainterReadyToUnlockSecondEpisode = new(painter.Id, ExplorerExperienceSeed.ExplorerWithRecordedTotalXp,
            painter.Episodes[0].Id, new DateTime(2026, 11, 15, 10, 0, 0, DateTimeKind.Utc));
        PainterReadyToUnlockSecondEpisode.SolveEpisode(painter.Episodes[0].Id, new DateTime(2026, 11, 15, 11, 0, 0, DateTimeKind.Utc));

        PainterReadyToUnlockSecondEpisodeWithoutCoinAccount = new(painter.Id,
            ChallengeProgressSeed.ExplorerAtLevelTenWithoutRecordedTotalXp,
            painter.Episodes[0].Id, new DateTime(2026, 11, 16, 10, 0, 0, DateTimeKind.Utc));
        PainterReadyToUnlockSecondEpisodeWithoutCoinAccount.SolveEpisode(painter.Episodes[0].Id, new DateTime(2026, 11, 16, 11, 0, 0, DateTimeKind.Utc));

        // The second and third episodes are unlocked when CoinAccountSeed records their prices.
        PainterWithLastEpisodeUnlocked = new(painter.Id, ExplorerExperienceSeed.ExplorerAtLastEpisodeOfPainter,
            painter.Episodes[0].Id, new DateTime(2026, 11, 19, 10, 0, 0, DateTimeKind.Utc));
        PainterWithLastEpisodeUnlocked.SolveEpisode(painter.Episodes[0].Id, new DateTime(2026, 11, 19, 11, 0, 0, DateTimeKind.Utc));
        PainterWithLastEpisodeUnlocked.UnlockEpisode(painter.Episodes[1].Id, new DateTime(2026, 11, 20, 10, 0, 0, DateTimeKind.Utc));
        PainterWithLastEpisodeUnlocked.SolveEpisode(painter.Episodes[1].Id, new DateTime(2026, 11, 20, 11, 0, 0, DateTimeKind.Utc));
        PainterWithLastEpisodeUnlocked.UnlockEpisode(painter.Episodes[2].Id, new DateTime(2026, 11, 21, 10, 0, 0, DateTimeKind.Utc));

        FinishedPainter = new(painter.Id, ExplorerExperienceSeed.ExplorerWhoFinishedPainter,
            painter.Episodes[0].Id, new DateTime(2026, 11, 19, 10, 0, 0, DateTimeKind.Utc));
        FinishedPainter.SolveEpisode(painter.Episodes[0].Id, new DateTime(2026, 11, 19, 11, 0, 0, DateTimeKind.Utc));
        FinishedPainter.UnlockEpisode(painter.Episodes[1].Id, new DateTime(2026, 11, 20, 10, 0, 0, DateTimeKind.Utc));
        FinishedPainter.SolveEpisode(painter.Episodes[1].Id, new DateTime(2026, 11, 20, 11, 0, 0, DateTimeKind.Utc));
        FinishedPainter.UnlockEpisode(painter.Episodes[2].Id, new DateTime(2026, 11, 21, 10, 0, 0, DateTimeKind.Utc));
        FinishedPainter.SolveEpisode(painter.Episodes[2].Id, new DateTime(2026, 11, 21, 11, 0, 0, DateTimeKind.Utc));
        FinishedPainter.Finish(ExplorerExperienceSeed.FinishedPainterAward, new DateTime(2026, 11, 21, 11, 0, 0, DateTimeKind.Utc));

        SecondExplorersRetiredMusician = new(StorySeed.RetiredMusician.Id, WellKnownUsers.SecondExplorer,
            StorySeed.RetiredMusician.Episodes[0].Id, new DateTime(2026, 10, 20, 10, 0, 0, DateTimeKind.Utc));

        ExplorersArchivedGardener = new(StorySeed.ArchivedGardener.Id, WellKnownUsers.Explorer,
            StorySeed.ArchivedGardener.Episodes[0].Id, new DateTime(2026, 9, 15, 10, 0, 0, DateTimeKind.Utc));
    }

    public static StoryPlay[] All =>
        [PainterReadyToUnlockSecondEpisode, PainterReadyToUnlockSecondEpisodeWithoutCoinAccount,
        PainterWithLastEpisodeUnlocked, FinishedPainter, SecondExplorersRetiredMusician, ExplorersArchivedGardener];
}

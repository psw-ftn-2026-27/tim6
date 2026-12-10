using Games.Domain.ChallengeProgresses;
using Shared.Tests;

namespace Social.Tests.Integration.Seeds;

internal static class ChallengeProgressSeed
{
    public static readonly ChallengeProgress ExplorerSolvedFortressGate;
    public static readonly ChallengeProgress ExplorerHalfwayThroughRiversideBench;
    public static readonly ChallengeProgress SecondExplorerSolvedSquareFountain;

    static ChallengeProgressSeed()
    {
        ExplorerSolvedFortressGate = new(LocationChallengeSeed.PublishedFortressGate.Id, WellKnownUsers.Explorer);
        ExplorerSolvedFortressGate.RecordResult(LocationChallengeSeed.PublishedFortressGate.Xp, true, new DateTime(2026, 11, 3, 10, 0, 0, DateTimeKind.Utc));

        ExplorerHalfwayThroughRiversideBench = new(LocationChallengeSeed.PublishedRiversideBench.Id, WellKnownUsers.Explorer);
        ExplorerHalfwayThroughRiversideBench.RecordResult(40, false, new DateTime(2026, 11, 4, 10, 0, 0, DateTimeKind.Utc));

        SecondExplorerSolvedSquareFountain = new(LocationChallengeSeed.PublishedSquareFountain.Id, WellKnownUsers.SecondExplorer);
        SecondExplorerSolvedSquareFountain.RecordResult(LocationChallengeSeed.PublishedSquareFountain.Xp, true, new DateTime(2026, 11, 5, 10, 0, 0, DateTimeKind.Utc));
    }

    public static ChallengeProgress[] All => [ExplorerSolvedFortressGate, ExplorerHalfwayThroughRiversideBench, SecondExplorerSolvedSquareFountain];
}

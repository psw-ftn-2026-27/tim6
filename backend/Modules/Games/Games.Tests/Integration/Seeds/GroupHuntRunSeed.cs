using Games.Domain.GroupHuntRuns;
using Shared.Tests;

namespace Games.Tests.Integration.Seeds;

internal static class GroupHuntRunSeed
{
    // A demo explorer that Identity creates in the Development environment, so their email is known.
    public static readonly Guid IdentityDemoExplorer = Guid.Parse("20000000-0000-0000-0000-000000000001");
    public const string IdentityDemoExplorerEmail = "explorer1@explorer.dev";

    // WellKnownUsers.Explorer has no Identity user, so their email is unknown.
    public static readonly GroupHuntRun CityCenterGroupOfDemoExplorerAndExplorer = new(
        GroupHuntSeed.PublishedCityCenter,
        [IdentityDemoExplorer, WellKnownUsers.Explorer],
        new DateTime(2026, 12, 1, 10, 0, 0, DateTimeKind.Utc),
        new Random(1));

    public static GroupHuntRun[] All => [CityCenterGroupOfDemoExplorerAndExplorer];
}

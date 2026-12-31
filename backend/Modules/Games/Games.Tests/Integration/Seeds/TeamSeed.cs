using Games.Domain.Teams;
using Shared.Tests;

namespace Games.Tests.Integration.Seeds;

internal static class TeamSeed
{
    private static readonly DateTime FormedAt = new(2026, 12, 20, 18, 0, 0, DateTimeKind.Utc);

    public static readonly Team ExplorerAndSecondExplorer = new(
        new TeamName("Team: Centar u grupi"), [WellKnownUsers.Explorer, WellKnownUsers.SecondExplorer], FormedAt);

    public static readonly Team ExplorerAndTwoLakeMembers = new(
        new TeamName("Ekipa sa jezera"),
        [WellKnownUsers.Explorer, GroupHuntRunSeed.LakeMemberWhoAccepted, GroupHuntRunSeed.LakeThirdMember],
        FormedAt.AddDays(1));

    // A team the explorer is not in.
    public static readonly Team SecondExplorerAndLakeMember = new(
        new TeamName("Most i jezero"), [WellKnownUsers.SecondExplorer, GroupHuntRunSeed.LakeMemberWhoHasNotAccepted],
        FormedAt.AddDays(2));

    // The demo explorer is known to Identity, so their email is shown.
    public static readonly Team DemoExplorerAndExplorer = new(
        new TeamName("Demo ekipa"), [GroupHuntRunSeed.IdentityDemoExplorer, WellKnownUsers.Explorer], FormedAt.AddDays(3));

    public static Team[] All =>
        [ExplorerAndSecondExplorer, ExplorerAndTwoLakeMembers, SecondExplorerAndLakeMember, DemoExplorerAndExplorer,
        TeamOfferSeed.VineyardTeamThatOneMemberLeft];
}

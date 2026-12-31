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

    // The members of the teams of TeamInvitationSeed; none of them plays a hunt or waits in a waiting room,
    // except GroupHuntRunSeed.InviteeWhoPlaysAHunt.
    public static readonly Guid MemberWhoInvites = Guid.Parse("00000000-0000-0000-0000-000000000601");
    public static readonly Guid SecondMemberWithoutInvitation = Guid.Parse("00000000-0000-0000-0000-000000000602");
    public static readonly Guid ThirdMemberWithoutInvitation = Guid.Parse("00000000-0000-0000-0000-000000000603");
    public static readonly Guid InviterOfActiveInvitation = Guid.Parse("00000000-0000-0000-0000-000000000611");
    public static readonly Guid FreeInvitee = Guid.Parse("00000000-0000-0000-0000-000000000612");
    public static readonly Guid InviterOneAnswerFromSettingOff = Guid.Parse("00000000-0000-0000-0000-000000000621");
    public static readonly Guid InviteeWhoAccepted = Guid.Parse("00000000-0000-0000-0000-000000000622");
    public static readonly Guid LastInviteeBeforeSettingOff = Guid.Parse("00000000-0000-0000-0000-000000000623");
    public static readonly Guid InviterOneDeclineFromEnding = Guid.Parse("00000000-0000-0000-0000-000000000631");
    public static readonly Guid InviteeWhoDeclined = Guid.Parse("00000000-0000-0000-0000-000000000632");
    public static readonly Guid LastInviteeBeforeEnding = Guid.Parse("00000000-0000-0000-0000-000000000633");
    public static readonly Guid InviterOfExpiredInvitation = Guid.Parse("00000000-0000-0000-0000-000000000641");
    public static readonly Guid InviteeWhoAcceptedBeforeTheDeadline = Guid.Parse("00000000-0000-0000-0000-000000000642");
    public static readonly Guid InviteeWhoDidNotAnswer = Guid.Parse("00000000-0000-0000-0000-000000000643");
    public static readonly Guid InviterInTeamOfTwo = Guid.Parse("00000000-0000-0000-0000-000000000651");
    public static readonly Guid InviteeInTeamOfTwo = Guid.Parse("00000000-0000-0000-0000-000000000652");
    public static readonly Guid FriendOfCityCenterSolver = Guid.Parse("00000000-0000-0000-0000-000000000661");
    public static readonly Guid InviterTwoAnswersFromFull = Guid.Parse("00000000-0000-0000-0000-000000000671");
    public static readonly Guid InviteeWhoAcceptedInTeamOfFour = Guid.Parse("00000000-0000-0000-0000-000000000672");
    public static readonly Guid FirstLastInviteeInTeamOfFour = Guid.Parse("00000000-0000-0000-0000-000000000673");
    public static readonly Guid SecondLastInviteeInTeamOfFour = Guid.Parse("00000000-0000-0000-0000-000000000674");

    public static readonly Team TeamWithoutInvitation = new(
        new TeamName("Team: Bez poziva"), [MemberWhoInvites, SecondMemberWithoutInvitation, ThirdMemberWithoutInvitation],
        FormedAt.AddDays(4));

    public static readonly Team TeamWithActiveInvitation = new(
        new TeamName("Team: Aktivan poziv"), [InviterOfActiveInvitation, FreeInvitee, GroupHuntRunSeed.InviteeWhoPlaysAHunt],
        FormedAt.AddDays(4));

    public static readonly Team TeamOneAnswerFromSettingOff = new(
        new TeamName("Team: Pred polazak"), [InviterOneAnswerFromSettingOff, InviteeWhoAccepted, LastInviteeBeforeSettingOff],
        FormedAt.AddDays(4));

    public static readonly Team TeamOneDeclineFromEnding = new(
        new TeamName("Team: Pred kraj"), [InviterOneDeclineFromEnding, InviteeWhoDeclined, LastInviteeBeforeEnding],
        FormedAt.AddDays(4));

    public static readonly Team TeamWithExpiredInvitation = new(
        new TeamName("Team: Istekao poziv"), [InviterOfExpiredInvitation, InviteeWhoAcceptedBeforeTheDeadline, InviteeWhoDidNotAnswer],
        FormedAt.AddDays(4));

    public static readonly Team TeamOfTwoWithActiveInvitation = new(
        new TeamName("Team: Dvoje"), [InviterInTeamOfTwo, InviteeInTeamOfTwo], FormedAt.AddDays(4));

    // Its first member solved the city center hunt, see ChallengeProgressSeed.
    public static readonly Team TeamOfCityCenterSolver = new(
        new TeamName("Team: Centar"), [ExplorerExperienceSeed.ExplorerRewardedByCityCenterGroup, FriendOfCityCenterSolver],
        FormedAt.AddDays(4));

    // Larger than the largest group of its invitation, so either of its last two members fills it alone.
    public static readonly Team TeamOfFourTwoAnswersFromFull = new(
        new TeamName("Team: Četvoro"),
        [InviterTwoAnswersFromFull, InviteeWhoAcceptedInTeamOfFour, FirstLastInviteeInTeamOfFour, SecondLastInviteeInTeamOfFour],
        FormedAt.AddDays(4));

    public static readonly Team TeamThatSetOffOnDeletedHunt = new(
        new TeamName("Team: Luka"), [GroupHuntRunSeed.HarborInviter, GroupHuntRunSeed.HarborInvitee], FormedAt.AddDays(4));

    public static Team[] All =>
        [ExplorerAndSecondExplorer, ExplorerAndTwoLakeMembers, SecondExplorerAndLakeMember, DemoExplorerAndExplorer,
        TeamOfferSeed.VineyardTeamThatOneMemberLeft, TeamWithoutInvitation, TeamWithActiveInvitation, TeamOneAnswerFromSettingOff,
        TeamOneDeclineFromEnding, TeamWithExpiredInvitation, TeamOfTwoWithActiveInvitation, TeamOfCityCenterSolver,
        TeamOfferSeed.OrchardTeamOfFirstTwo, TeamThatSetOffOnDeletedHunt, TeamOfFourTwoAnswersFromFull];
}

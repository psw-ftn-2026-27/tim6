using Shared.Tests;
using Social.Domain.Trips;

namespace Social.Tests.Integration.Seeds;

internal static class TripSeed
{
    private static readonly DateOnly CreatedOn = new(2026, 12, 1);
    private static readonly DateTime InvitedAt = new(2026, 12, 1, 12, 0, 0, DateTimeKind.Utc);

    public static readonly Trip NamedViennaTrip = new(WellKnownUsers.Explorer, "Advent u Beču", new Destination("Beč", 48.2082, 16.3738), new TripPeriod(new DateOnly(2031, 12, 10), new DateOnly(2031, 12, 14)), CreatedOn);
    public static readonly Trip UnnamedPragueTrip = new(WellKnownUsers.Explorer, null, new Destination("Prag", 50.0755, 14.4378), new TripPeriod(new DateOnly(2031, 5, 1), new DateOnly(2031, 5, 4)), CreatedOn);
    public static readonly Trip SecondExplorersBudapestTrip = new(WellKnownUsers.SecondExplorer, "Vikend u Budimpešti", new Destination("Budimpešta", 47.4979, 19.0402), new TripPeriod(new DateOnly(2031, 9, 5), new DateOnly(2031, 9, 7)), CreatedOn);

    public static readonly Trip SecondDemoExplorersRomeTripWithoutInvitations = new(FollowSeed.SecondDemoExplorer, "Rim na proleće", new Destination("Rim", 41.9028, 12.4964), new TripPeriod(new DateOnly(2031, 4, 10), new DateOnly(2031, 4, 14)), CreatedOn);

    public static readonly Trip SecondDemoExplorersAthensTripWithThirdDemoExplorersInvitation;
    public static readonly Trip SecondDemoExplorersParisTripWithThirdDemoExplorerAsMember;
    public static readonly Trip SecondDemoExplorersEndedSofiaTripWithThirdDemoExplorersInvitation;
    public static readonly Trip ThirdDemoExplorersLyonTripDuringParisTripWithTwoMembers;
    public static readonly Trip SecondDemoExplorersNoviSadTripWithThirdDemoExplorerAsMember;
    public static readonly Trip SecondDemoExplorersLjubljanaTripThatTwoMembersLeft;
    public static readonly Trip SecondDemoExplorersKarlovciTripWithThirdDemoExplorerAsMember;

    static TripSeed()
    {
        SecondDemoExplorersAthensTripWithThirdDemoExplorersInvitation = new(FollowSeed.SecondDemoExplorer, "Atina i ostrva", new Destination("Atina", 37.9838, 23.7275), new TripPeriod(new DateOnly(2031, 7, 1), new DateOnly(2031, 7, 10)), CreatedOn);
        SecondDemoExplorersAthensTripWithThirdDemoExplorersInvitation.Invite(FollowSeed.SecondDemoExplorer, FollowSeed.ThirdDemoExplorer, InvitedAt);

        SecondDemoExplorersParisTripWithThirdDemoExplorerAsMember = new(FollowSeed.SecondDemoExplorer, "Pariz u oktobru", new Destination("Pariz", 48.8566, 2.3522), new TripPeriod(new DateOnly(2031, 10, 3), new DateOnly(2031, 10, 8)), CreatedOn);
        SecondDemoExplorersParisTripWithThirdDemoExplorerAsMember.Invite(FollowSeed.SecondDemoExplorer, FollowSeed.ThirdDemoExplorer, InvitedAt);
        SecondDemoExplorersParisTripWithThirdDemoExplorerAsMember.AcceptInvitation(FollowSeed.ThirdDemoExplorer, CreatedOn);

        SecondDemoExplorersEndedSofiaTripWithThirdDemoExplorersInvitation = new(FollowSeed.SecondDemoExplorer, "Vikend u Sofiji", new Destination("Sofija", 42.6977, 23.3219), new TripPeriod(new DateOnly(2026, 12, 4), new DateOnly(2026, 12, 6)), CreatedOn);
        SecondDemoExplorersEndedSofiaTripWithThirdDemoExplorersInvitation.Invite(FollowSeed.SecondDemoExplorer, FollowSeed.ThirdDemoExplorer, InvitedAt);

        ThirdDemoExplorersLyonTripDuringParisTripWithTwoMembers = new(FollowSeed.ThirdDemoExplorer, "Izlet u Lion", new Destination("Lion", 45.7640, 4.8357), new TripPeriod(new DateOnly(2031, 10, 5), new DateOnly(2031, 10, 6)), CreatedOn);
        ThirdDemoExplorersLyonTripDuringParisTripWithTwoMembers.Invite(FollowSeed.ThirdDemoExplorer, FollowSeed.SecondDemoExplorer, InvitedAt);
        ThirdDemoExplorersLyonTripDuringParisTripWithTwoMembers.AcceptInvitation(FollowSeed.SecondDemoExplorer, CreatedOn);
        ThirdDemoExplorersLyonTripDuringParisTripWithTwoMembers.Invite(FollowSeed.ThirdDemoExplorer, FollowSeed.DemoExplorer, InvitedAt);
        ThirdDemoExplorersLyonTripDuringParisTripWithTwoMembers.AcceptInvitation(FollowSeed.DemoExplorer, CreatedOn);

        SecondDemoExplorersNoviSadTripWithThirdDemoExplorerAsMember = new(FollowSeed.SecondDemoExplorer, "Novi Sad u novembru", new Destination("Novi Sad", 45.2671, 19.8335), new TripPeriod(new DateOnly(2031, 11, 7), new DateOnly(2031, 11, 9)), CreatedOn);
        SecondDemoExplorersNoviSadTripWithThirdDemoExplorerAsMember.Invite(FollowSeed.SecondDemoExplorer, FollowSeed.ThirdDemoExplorer, InvitedAt);
        SecondDemoExplorersNoviSadTripWithThirdDemoExplorerAsMember.AcceptInvitation(FollowSeed.ThirdDemoExplorer, CreatedOn);

        SecondDemoExplorersLjubljanaTripThatTwoMembersLeft = new(FollowSeed.SecondDemoExplorer, "Ljubljana u junu", new Destination("Ljubljana", 46.0569, 14.5058), new TripPeriod(new DateOnly(2031, 6, 6), new DateOnly(2031, 6, 8)), CreatedOn);
        SecondDemoExplorersLjubljanaTripThatTwoMembersLeft.Invite(FollowSeed.SecondDemoExplorer, FollowSeed.ThirdDemoExplorer, InvitedAt);
        SecondDemoExplorersLjubljanaTripThatTwoMembersLeft.AcceptInvitation(FollowSeed.ThirdDemoExplorer, CreatedOn);
        SecondDemoExplorersLjubljanaTripThatTwoMembersLeft.Leave(FollowSeed.ThirdDemoExplorer);
        SecondDemoExplorersLjubljanaTripThatTwoMembersLeft.Invite(FollowSeed.SecondDemoExplorer, FollowSeed.DemoExplorer, InvitedAt);
        SecondDemoExplorersLjubljanaTripThatTwoMembersLeft.AcceptInvitation(FollowSeed.DemoExplorer, CreatedOn);
        SecondDemoExplorersLjubljanaTripThatTwoMembersLeft.Leave(FollowSeed.DemoExplorer);

        SecondDemoExplorersKarlovciTripWithThirdDemoExplorerAsMember = new(FollowSeed.SecondDemoExplorer, "Karlovci u avgustu", new Destination("Sremski Karlovci", 45.2028, 19.9336), new TripPeriod(new DateOnly(2031, 8, 20), new DateOnly(2031, 8, 24)), CreatedOn);
        SecondDemoExplorersKarlovciTripWithThirdDemoExplorerAsMember.Invite(FollowSeed.SecondDemoExplorer, FollowSeed.ThirdDemoExplorer, InvitedAt);
        SecondDemoExplorersKarlovciTripWithThirdDemoExplorerAsMember.AcceptInvitation(FollowSeed.ThirdDemoExplorer, CreatedOn);
    }

    public static Trip[] All =>
    [
        NamedViennaTrip,
        UnnamedPragueTrip,
        SecondExplorersBudapestTrip,
        SecondDemoExplorersRomeTripWithoutInvitations,
        SecondDemoExplorersAthensTripWithThirdDemoExplorersInvitation,
        SecondDemoExplorersParisTripWithThirdDemoExplorerAsMember,
        SecondDemoExplorersEndedSofiaTripWithThirdDemoExplorersInvitation,
        ThirdDemoExplorersLyonTripDuringParisTripWithTwoMembers,
        SecondDemoExplorersNoviSadTripWithThirdDemoExplorerAsMember,
        SecondDemoExplorersLjubljanaTripThatTwoMembersLeft,
        SecondDemoExplorersKarlovciTripWithThirdDemoExplorerAsMember
    ];
}

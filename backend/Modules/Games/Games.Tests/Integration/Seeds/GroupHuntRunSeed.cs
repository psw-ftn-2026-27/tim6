using Games.Domain.GroupHuntRuns;
using Shared.Tests;

namespace Games.Tests.Integration.Seeds;

internal static class GroupHuntRunSeed
{
    // A demo explorer that Identity creates in the Development environment, so their email is known.
    public static readonly Guid IdentityDemoExplorer = Guid.Parse("20000000-0000-0000-0000-000000000001");
    public const string IdentityDemoExplorerEmail = "explorer1@explorer.dev";

    // A member who has never earned XP, so they have neither a progress nor a recorded total XP.
    public static readonly Guid MemberWithoutExperience = Guid.Parse("00000000-0000-0000-0000-000000000301");

    // The members of FortressGateGroupWaitingAtFirstStation, who have never earned XP either.
    public static readonly Guid MemberWaitingAtFirstStation = Guid.Parse("00000000-0000-0000-0000-000000000302");
    public static readonly Guid MemberNotYetAtFirstStation = Guid.Parse("00000000-0000-0000-0000-000000000303");

    // The members of FortressGateGroupWaitingAtLastStation who have never earned XP; its third member
    // is ExplorerExperienceSeed.ExplorerWhoSolvedFortressGateHuntEarlier.
    public static readonly Guid MemberWaitingAtLastStation = Guid.Parse("00000000-0000-0000-0000-000000000306");
    public static readonly Guid MemberNotYetAtLastStation = Guid.Parse("00000000-0000-0000-0000-000000000307");

    // WellKnownUsers.Explorer has no Identity user, so their email is unknown.
    public static readonly GroupHuntRun CityCenterGroupOfDemoExplorerAndExplorer = new(
        GroupHuntSeed.PublishedCityCenter,
        [IdentityDemoExplorer, WellKnownUsers.Explorer],
        new DateTime(2026, 12, 1, 10, 0, 0, DateTimeKind.Utc),
        new Random(1));

    // The group found the first two stations and one member waits at the last one, so the other
    // member's arrival there completes the hunt.
    public static readonly GroupHuntRun DanubeParkGroupWaitingAtLastStation;

    // One member waits at the first station, so the other member's arrival there unlocks the second.
    // Two seeded runs holding the same clues of one station would share the clue instances, which EF
    // stores for only one of them, so the other run of this hunt is at another station. The deadline
    // tests of the waiting rooms expect a single run of the bridge hunt, so neither plays that one.
    public static readonly GroupHuntRun FortressGateGroupWaitingAtFirstStation;

    // The group found the first two stations and one member waits at the last one, so another member's
    // arrival there completes the hunt. One of the three had solved it earlier with another group.
    public static readonly GroupHuntRun FortressGateGroupWaitingAtLastStation;

    // The group found all three stations a day, two hours and three minutes after it formed. Its
    // progresses are in ChallengeProgressSeed: one member was rewarded by this group, the other had
    // solved the hunt earlier with another group.
    public static readonly GroupHuntRun CityCenterGroupThatCompletedTheHunt;

    // The members of LakeGroupWithOpenTeamOffer, who have never earned XP and are in no seeded team together.
    public static readonly Guid LakeMemberWhoAccepted = Guid.Parse("00000000-0000-0000-0000-000000000401");
    public static readonly Guid LakeMemberWhoHasNotAccepted = Guid.Parse("00000000-0000-0000-0000-000000000402");
    public static readonly Guid LakeThirdMember = Guid.Parse("00000000-0000-0000-0000-000000000403");

    // The group found all three stations and the ten minutes to stay a team have not run out; its offer
    // is in TeamOfferSeed.
    public static readonly GroupHuntRun LakeGroupWithOpenTeamOffer;

    // The members of VineyardGroupThatStayedATeam; all three accepted, and the last one later left the team.
    public static readonly Guid VineyardMemberInTeam = Guid.Parse("00000000-0000-0000-0000-000000000501");
    public static readonly Guid VineyardSecondMemberInTeam = Guid.Parse("00000000-0000-0000-0000-000000000502");
    public static readonly Guid VineyardMemberWhoLeftTheTeam = Guid.Parse("00000000-0000-0000-0000-000000000503");

    // The group found all three stations long ago; its offer and team are in TeamOfferSeed.
    public static readonly GroupHuntRun VineyardGroupThatStayedATeam;

    // A member of TeamSeed.TeamWithActiveInvitation who plays a hunt, and their partner in it.
    public static readonly Guid InviteeWhoPlaysAHunt = Guid.Parse("00000000-0000-0000-0000-000000000613");
    public static readonly Guid TowerPartnerOfInvitee = Guid.Parse("00000000-0000-0000-0000-000000000619");

    // Formed ten minutes ago and in progress, so it keeps its members busy for the whole test run.
    public static readonly GroupHuntRun TowerGroupOfInviteeWhoPlaysAHunt;

    // The members of OrchardGroupWithTeamOfFirstTwo; the first two stayed a team, the third has not accepted.
    public static readonly Guid OrchardFirstMember = Guid.Parse("00000000-0000-0000-0000-000000000701");
    public static readonly Guid OrchardSecondMember = Guid.Parse("00000000-0000-0000-0000-000000000702");
    public static readonly Guid OrchardThirdMember = Guid.Parse("00000000-0000-0000-0000-000000000703");

    // The group found all three stations and the ten minutes to stay a team have not run out; its offer
    // and team are in TeamOfferSeed.
    public static readonly GroupHuntRun OrchardGroupWithTeamOfFirstTwo;

    // The members of HarborGroupOfDeletedHunt, a team that set off half an hour ago on a hunt that was
    // deleted afterwards; without the hunt the run stays in progress, see TeamInvitationSeed.
    public static readonly Guid HarborInviter = Guid.Parse("00000000-0000-0000-0000-000000000711");
    public static readonly Guid HarborInvitee = Guid.Parse("00000000-0000-0000-0000-000000000712");
    public static readonly GroupHuntRun HarborGroupOfDeletedHunt;

    // The members of MillGroupWithOfferAcceptedByOne, a group that completed its hunt; only the first
    // accepted the offer to stay a team, so the other two accepting at the same moment would each form one.
    public static readonly Guid MillFirstMember = Guid.Parse("00000000-0000-0000-0000-000000000721");
    public static readonly Guid MillSecondMember = Guid.Parse("00000000-0000-0000-0000-000000000722");
    public static readonly Guid MillThirdMember = Guid.Parse("00000000-0000-0000-0000-000000000723");
    public static readonly GroupHuntRun MillGroupWithOfferAcceptedByOne;

    static GroupHuntRunSeed()
    {
        // Temporary, like the waiting rooms: the arrival at the last station is half an hour ahead, so
        // it stays valid for the whole test run instead of expiring five minutes after the seeds are
        // built, until the platform team adds a replaceable clock.
        var now = DateTime.UtcNow;
        var hunt = GroupHuntSeed.PublishedDanubeParkWithoutWaitingRoom;

        DanubeParkGroupWaitingAtLastStation = new(hunt,
            [ExplorerExperienceSeed.ExplorerWithRecordedTotalXp, MemberWithoutExperience], now.AddHours(-1), new Random(1));
        DanubeParkGroupWaitingAtLastStation.CheckIn(new CheckInRequest(ExplorerExperienceSeed.ExplorerWithRecordedTotalXp,
            hunt.Stations[0].Location!, now.AddMinutes(-50)), hunt, new Random(1));
        DanubeParkGroupWaitingAtLastStation.CheckIn(new CheckInRequest(MemberWithoutExperience,
            hunt.Stations[0].Location!, now.AddMinutes(-49)), hunt, new Random(1));
        DanubeParkGroupWaitingAtLastStation.CheckIn(new CheckInRequest(ExplorerExperienceSeed.ExplorerWithRecordedTotalXp,
            hunt.Stations[1].Location!, now.AddMinutes(-40)), hunt, new Random(1));
        DanubeParkGroupWaitingAtLastStation.CheckIn(new CheckInRequest(MemberWithoutExperience,
            hunt.Stations[1].Location!, now.AddMinutes(-39)), hunt, new Random(1));
        DanubeParkGroupWaitingAtLastStation.CheckIn(new CheckInRequest(ExplorerExperienceSeed.ExplorerWithRecordedTotalXp,
            hunt.Stations[2].Location!, now.AddMinutes(30)), hunt, new Random(1));

        // The arrival is half an hour ahead for the same reason as above.
        var fortressGate = GroupHuntSeed.PublishedFortressGateForUpToFour;
        FortressGateGroupWaitingAtFirstStation = new(fortressGate,
            [MemberWaitingAtFirstStation, MemberNotYetAtFirstStation], now.AddMinutes(-10), new Random(1));
        FortressGateGroupWaitingAtFirstStation.CheckIn(new CheckInRequest(MemberWaitingAtFirstStation,
            fortressGate.Stations[0].Location!, now.AddMinutes(30)), fortressGate, new Random(1));

        FortressGateGroupWaitingAtLastStation = new(fortressGate,
            [MemberWaitingAtLastStation, MemberNotYetAtLastStation, ExplorerExperienceSeed.ExplorerWhoSolvedFortressGateHuntEarlier],
            now.AddHours(-1), new Random(1));
        FortressGateGroupWaitingAtLastStation.CheckIn(new CheckInRequest(MemberWaitingAtLastStation,
            fortressGate.Stations[0].Location!, now.AddMinutes(-50)), fortressGate, new Random(1));
        FortressGateGroupWaitingAtLastStation.CheckIn(new CheckInRequest(MemberNotYetAtLastStation,
            fortressGate.Stations[0].Location!, now.AddMinutes(-49)), fortressGate, new Random(1));
        FortressGateGroupWaitingAtLastStation.CheckIn(new CheckInRequest(MemberWaitingAtLastStation,
            fortressGate.Stations[1].Location!, now.AddMinutes(-40)), fortressGate, new Random(1));
        FortressGateGroupWaitingAtLastStation.CheckIn(new CheckInRequest(MemberNotYetAtLastStation,
            fortressGate.Stations[1].Location!, now.AddMinutes(-39)), fortressGate, new Random(1));
        FortressGateGroupWaitingAtLastStation.CheckIn(new CheckInRequest(MemberWaitingAtLastStation,
            fortressGate.Stations[2].Location!, now.AddMinutes(30)), fortressGate, new Random(1));

        var cityCenter = GroupHuntSeed.PublishedCityCenter;

        var rewarded = ExplorerExperienceSeed.ExplorerRewardedByCityCenterGroup;
        var solvedEarlier = ExplorerExperienceSeed.ExplorerWhoSolvedCityCenterEarlier;
        var formedAt = new DateTime(2026, 12, 2, 10, 0, 0, DateTimeKind.Utc);
        CityCenterGroupThatCompletedTheHunt = new(cityCenter, [rewarded, solvedEarlier], formedAt, new Random(1));
        CityCenterGroupThatCompletedTheHunt.CheckIn(new CheckInRequest(rewarded,
            cityCenter.Stations[0].Location!, formedAt.AddMinutes(10)), cityCenter, new Random(1));
        CityCenterGroupThatCompletedTheHunt.CheckIn(new CheckInRequest(solvedEarlier,
            cityCenter.Stations[0].Location!, formedAt.AddMinutes(11)), cityCenter, new Random(1));
        CityCenterGroupThatCompletedTheHunt.CheckIn(new CheckInRequest(rewarded,
            cityCenter.Stations[1].Location!, formedAt.AddMinutes(20)), cityCenter, new Random(1));
        CityCenterGroupThatCompletedTheHunt.CheckIn(new CheckInRequest(solvedEarlier,
            cityCenter.Stations[1].Location!, formedAt.AddMinutes(21)), cityCenter, new Random(1));
        CityCenterGroupThatCompletedTheHunt.CheckIn(new CheckInRequest(rewarded,
            cityCenter.Stations[2].Location!, formedAt.AddDays(1).AddHours(2).AddMinutes(2)), cityCenter, new Random(1));
        CityCenterGroupThatCompletedTheHunt.CheckIn(new CheckInRequest(solvedEarlier,
            cityCenter.Stations[2].Location!, formedAt.AddDays(1).AddHours(2).AddMinutes(3)), cityCenter, new Random(1));

        // The last station is found twenty minutes ahead, for the same reason as above, so the ten
        // minutes to stay a team last for the whole test run.
        var lake = GroupHuntSeed.PublishedLakeForUpToThree;
        LakeGroupWithOpenTeamOffer = new(lake,
            [LakeMemberWhoAccepted, LakeMemberWhoHasNotAccepted, LakeThirdMember], now.AddHours(-1), new Random(1));
        LakeGroupWithOpenTeamOffer.CheckIn(new CheckInRequest(LakeMemberWhoAccepted,
            lake.Stations[0].Location!, now.AddMinutes(-40)), lake, new Random(1));
        LakeGroupWithOpenTeamOffer.CheckIn(new CheckInRequest(LakeMemberWhoHasNotAccepted,
            lake.Stations[0].Location!, now.AddMinutes(-39)), lake, new Random(1));
        LakeGroupWithOpenTeamOffer.CheckIn(new CheckInRequest(LakeMemberWhoAccepted,
            lake.Stations[1].Location!, now.AddMinutes(-30)), lake, new Random(1));
        LakeGroupWithOpenTeamOffer.CheckIn(new CheckInRequest(LakeMemberWhoHasNotAccepted,
            lake.Stations[1].Location!, now.AddMinutes(-29)), lake, new Random(1));
        LakeGroupWithOpenTeamOffer.CheckIn(new CheckInRequest(LakeMemberWhoAccepted,
            lake.Stations[2].Location!, now.AddMinutes(19)), lake, new Random(1));
        LakeGroupWithOpenTeamOffer.CheckIn(new CheckInRequest(LakeMemberWhoHasNotAccepted,
            lake.Stations[2].Location!, now.AddMinutes(20)), lake, new Random(1));

        var vineyard = GroupHuntSeed.PublishedVineyardForUpToThree;
        var vineyardFormedAt = new DateTime(2026, 12, 5, 10, 0, 0, DateTimeKind.Utc);
        VineyardGroupThatStayedATeam = new(vineyard,
            [VineyardMemberInTeam, VineyardSecondMemberInTeam, VineyardMemberWhoLeftTheTeam], vineyardFormedAt, new Random(1));
        VineyardGroupThatStayedATeam.CheckIn(new CheckInRequest(VineyardMemberInTeam,
            vineyard.Stations[0].Location!, vineyardFormedAt.AddMinutes(10)), vineyard, new Random(1));
        VineyardGroupThatStayedATeam.CheckIn(new CheckInRequest(VineyardSecondMemberInTeam,
            vineyard.Stations[0].Location!, vineyardFormedAt.AddMinutes(11)), vineyard, new Random(1));
        VineyardGroupThatStayedATeam.CheckIn(new CheckInRequest(VineyardMemberInTeam,
            vineyard.Stations[1].Location!, vineyardFormedAt.AddMinutes(20)), vineyard, new Random(1));
        VineyardGroupThatStayedATeam.CheckIn(new CheckInRequest(VineyardSecondMemberInTeam,
            vineyard.Stations[1].Location!, vineyardFormedAt.AddMinutes(21)), vineyard, new Random(1));
        VineyardGroupThatStayedATeam.CheckIn(new CheckInRequest(VineyardMemberInTeam,
            vineyard.Stations[2].Location!, vineyardFormedAt.AddMinutes(30)), vineyard, new Random(1));
        VineyardGroupThatStayedATeam.CheckIn(new CheckInRequest(VineyardSecondMemberInTeam,
            vineyard.Stations[2].Location!, vineyardFormedAt.AddMinutes(31)), vineyard, new Random(1));

        TowerGroupOfInviteeWhoPlaysAHunt = new(GroupHuntSeed.PublishedTowerForThreeToFour,
            [InviteeWhoPlaysAHunt, TowerPartnerOfInvitee], now.AddMinutes(-10), new Random(1));

        // The last station is found twenty minutes ahead, as for the lake group.
        var orchard = GroupHuntSeed.PublishedOrchardForUpToThree;
        OrchardGroupWithTeamOfFirstTwo = new(orchard,
            [OrchardFirstMember, OrchardSecondMember, OrchardThirdMember], now.AddHours(-1), new Random(1));
        OrchardGroupWithTeamOfFirstTwo.CheckIn(new CheckInRequest(OrchardFirstMember,
            orchard.Stations[0].Location!, now.AddMinutes(-40)), orchard, new Random(1));
        OrchardGroupWithTeamOfFirstTwo.CheckIn(new CheckInRequest(OrchardSecondMember,
            orchard.Stations[0].Location!, now.AddMinutes(-39)), orchard, new Random(1));
        OrchardGroupWithTeamOfFirstTwo.CheckIn(new CheckInRequest(OrchardFirstMember,
            orchard.Stations[1].Location!, now.AddMinutes(-30)), orchard, new Random(1));
        OrchardGroupWithTeamOfFirstTwo.CheckIn(new CheckInRequest(OrchardSecondMember,
            orchard.Stations[1].Location!, now.AddMinutes(-29)), orchard, new Random(1));
        OrchardGroupWithTeamOfFirstTwo.CheckIn(new CheckInRequest(OrchardFirstMember,
            orchard.Stations[2].Location!, now.AddMinutes(19)), orchard, new Random(1));
        OrchardGroupWithTeamOfFirstTwo.CheckIn(new CheckInRequest(OrchardSecondMember,
            orchard.Stations[2].Location!, now.AddMinutes(20)), orchard, new Random(1));

        HarborGroupOfDeletedHunt = new(GroupHuntSeed.DeletedHarborForUpToThree, [HarborInviter, HarborInvitee],
            now.AddMinutes(-29), new Random(1));

        var mill = GroupHuntSeed.PublishedMillForUpToThree;
        MillGroupWithOfferAcceptedByOne = new(mill, [MillFirstMember, MillSecondMember, MillThirdMember],
            now.AddHours(-1), new Random(1));
        MillGroupWithOfferAcceptedByOne.CheckIn(new CheckInRequest(MillFirstMember,
            mill.Stations[0].Location!, now.AddMinutes(-40)), mill, new Random(1));
        MillGroupWithOfferAcceptedByOne.CheckIn(new CheckInRequest(MillSecondMember,
            mill.Stations[0].Location!, now.AddMinutes(-39)), mill, new Random(1));
        MillGroupWithOfferAcceptedByOne.CheckIn(new CheckInRequest(MillFirstMember,
            mill.Stations[1].Location!, now.AddMinutes(-30)), mill, new Random(1));
        MillGroupWithOfferAcceptedByOne.CheckIn(new CheckInRequest(MillSecondMember,
            mill.Stations[1].Location!, now.AddMinutes(-29)), mill, new Random(1));
        MillGroupWithOfferAcceptedByOne.CheckIn(new CheckInRequest(MillFirstMember,
            mill.Stations[2].Location!, now.AddMinutes(19)), mill, new Random(1));
        MillGroupWithOfferAcceptedByOne.CheckIn(new CheckInRequest(MillSecondMember,
            mill.Stations[2].Location!, now.AddMinutes(20)), mill, new Random(1));
    }

    public static GroupHuntRun[] All =>
        [CityCenterGroupOfDemoExplorerAndExplorer, DanubeParkGroupWaitingAtLastStation, FortressGateGroupWaitingAtFirstStation,
        FortressGateGroupWaitingAtLastStation, CityCenterGroupThatCompletedTheHunt,
        LakeGroupWithOpenTeamOffer, VineyardGroupThatStayedATeam,
        TowerGroupOfInviteeWhoPlaysAHunt, OrchardGroupWithTeamOfFirstTwo, HarborGroupOfDeletedHunt,
        MillGroupWithOfferAcceptedByOne];
}

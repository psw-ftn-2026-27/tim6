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
    }

    public static GroupHuntRun[] All =>
        [CityCenterGroupOfDemoExplorerAndExplorer, DanubeParkGroupWaitingAtLastStation, FortressGateGroupWaitingAtFirstStation,
        FortressGateGroupWaitingAtLastStation, CityCenterGroupThatCompletedTheHunt];
}

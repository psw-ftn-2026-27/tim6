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

    // WellKnownUsers.Explorer has no Identity user, so their email is unknown.
    public static readonly GroupHuntRun CityCenterGroupOfDemoExplorerAndExplorer = new(
        GroupHuntSeed.PublishedCityCenter,
        [IdentityDemoExplorer, WellKnownUsers.Explorer],
        new DateTime(2026, 12, 1, 10, 0, 0, DateTimeKind.Utc),
        new Random(1));

    // The group found the first two stations and one member waits at the last one, so the other
    // member's arrival there completes the hunt.
    public static readonly GroupHuntRun DanubeParkGroupWaitingAtLastStation;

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
    }

    public static GroupHuntRun[] All => [CityCenterGroupOfDemoExplorerAndExplorer, DanubeParkGroupWaitingAtLastStation];
}

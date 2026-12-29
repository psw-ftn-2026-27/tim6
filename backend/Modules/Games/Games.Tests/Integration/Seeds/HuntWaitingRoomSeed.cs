using Games.Domain.HuntWaitingRooms;
using Shared.Tests;

namespace Games.Tests.Integration.Seeds;

internal static class HuntWaitingRoomSeed
{
    public static readonly Guid StaleWaiter = Guid.Parse("00000000-0000-0000-0000-000000000201");
    public static readonly Guid FirstWaiterPastDeadline = Guid.Parse("00000000-0000-0000-0000-000000000202");
    public static readonly Guid SecondWaiterPastDeadline = Guid.Parse("00000000-0000-0000-0000-000000000203");

    public static readonly HuntWaitingRoom CityCenterWithWaitingSecondExplorerAndStaleWaiter;
    public static readonly Guid FirstWaiterOnRetiredHunt = Guid.Parse("00000000-0000-0000-0000-000000000204");
    public static readonly Guid SecondWaiterOnRetiredHunt = Guid.Parse("00000000-0000-0000-0000-000000000205");

    public static readonly HuntWaitingRoom BridgeWithTwoWaitersPastDeadline;
    public static readonly HuntWaitingRoom RetiredRiverIslandWithTwoWaitersPastDeadline;
    public static readonly Guid LoneWaiterAtFortressGate = Guid.Parse("00000000-0000-0000-0000-000000000206");
    public static readonly HuntWaitingRoom FortressGateWithOneWaiter;

    static HuntWaitingRoomSeed()
    {
        // Temporary, like the social challenge runs: a waiter who joins half an hour ahead stays
        // counted for the whole test run instead of going stale two minutes after the seeds are
        // built, until the platform team adds a replaceable clock.
        var now = DateTime.UtcNow;

        // The published hunt with one explorer in its waiting room; the stale waiter is not counted.
        CityCenterWithWaitingSecondExplorerAndStaleWaiter = new(GroupHuntSeed.PublishedCityCenter);
        CityCenterWithWaitingSecondExplorerAndStaleWaiter.Join(StaleWaiter, now.AddMinutes(-10));
        CityCenterWithWaitingSecondExplorerAndStaleWaiter.Join(WellKnownUsers.SecondExplorer, now.AddMinutes(30));

        // The first waiter joined half an hour ahead and is counted at every moment of the test run. The
        // second joined fifteen minutes ago, when both were counted, which started the deadline that
        // expired five minutes ago, and came back half an hour ahead. A room cancels its deadline when
        // fewer than the smallest group are counted, so each join keeps both counted at its moment.
        BridgeWithTwoWaitersPastDeadline = new(GroupHuntSeed.PublishedBridgeForUpToThree);
        BridgeWithTwoWaitersPastDeadline.Join(FirstWaiterPastDeadline, now.AddMinutes(30));
        BridgeWithTwoWaitersPastDeadline.Join(SecondWaiterPastDeadline, now.AddMinutes(-15));
        BridgeWithTwoWaitersPastDeadline.Join(SecondWaiterPastDeadline, now.AddMinutes(30));

        // Like the bridge, but its hunt is retired and no longer accepts players; were it published,
        // its expired deadline would form a group of the two counted waiters.
        RetiredRiverIslandWithTwoWaitersPastDeadline = new(GroupHuntSeed.RetiredRiverIslandForUpToThree);
        RetiredRiverIslandWithTwoWaitersPastDeadline.Join(FirstWaiterOnRetiredHunt, now.AddMinutes(30));
        RetiredRiverIslandWithTwoWaitersPastDeadline.Join(SecondWaiterOnRetiredHunt, now.AddMinutes(-15));
        RetiredRiverIslandWithTwoWaitersPastDeadline.Join(SecondWaiterOnRetiredHunt, now.AddMinutes(30));

        // One counted waiter in a room for groups of two to four, so the next explorer starts the deadline.
        FortressGateWithOneWaiter = new(GroupHuntSeed.PublishedFortressGateForUpToFour);
        FortressGateWithOneWaiter.Join(LoneWaiterAtFortressGate, now.AddMinutes(30));
    }

    public static HuntWaitingRoom[] All => [CityCenterWithWaitingSecondExplorerAndStaleWaiter, BridgeWithTwoWaitersPastDeadline, RetiredRiverIslandWithTwoWaitersPastDeadline, FortressGateWithOneWaiter];
}

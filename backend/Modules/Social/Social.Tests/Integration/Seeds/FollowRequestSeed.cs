using Shared.Tests;
using Social.Domain.Following;

namespace Social.Tests.Integration.Seeds;

/// <summary>
/// Follow requests of the baseline described in <see cref="FollowSeed"/>. A request is deleted once it is
/// accepted or rejected, so every request here is pending.
/// </summary>
internal static class FollowRequestSeed
{
    public static readonly FollowRequest SecondExplorerPendingRequestToExplorer =
        new(WellKnownUsers.SecondExplorer, WellKnownUsers.Explorer);

    public static readonly FollowRequest ThirdExplorerPendingRequestToExplorer =
        new(FollowSeed.ThirdExplorer, WellKnownUsers.Explorer);

    public static readonly FollowRequest ExplorerPendingRequestToThirdExplorer =
        new(WellKnownUsers.Explorer, FollowSeed.ThirdExplorer);

    public static readonly FollowRequest DemoExplorerPendingRequestToThirdDemoExplorer =
        new(FollowSeed.DemoExplorer, FollowSeed.ThirdDemoExplorer);

    public static readonly FollowRequest FourthExplorerPendingRequestToAlreadyFollowedThirdExplorer =
        new(FollowSeed.FourthExplorer, FollowSeed.ThirdExplorer);

    public static FollowRequest[] All =>
    [
        SecondExplorerPendingRequestToExplorer,
        ThirdExplorerPendingRequestToExplorer,
        ExplorerPendingRequestToThirdExplorer,
        DemoExplorerPendingRequestToThirdDemoExplorer,
        FourthExplorerPendingRequestToAlreadyFollowedThirdExplorer
    ];
}

using Shared.Tests;
using Social.Domain.Following;

namespace Social.Tests.Integration.Seeds;

/// <summary>
/// Follow baseline built from the three well-known users plus <see cref="ThirdExplorer"/> and
/// <see cref="FourthExplorer"/>, users local to this test project, because three users give only three pairs
/// and the follow tests need seven states. Follows are stored in the graph, so the test base class writes
/// <see cref="All"/> there. Together with <see cref="FollowRequestSeed"/> it describes:
/// <list type="bullet">
/// <item>Administrator and Explorer have no relationship at all.</item>
/// <item>Administrator and SecondExplorer follow each other.</item>
/// <item>SecondExplorer has a request to Explorer awaiting an answer, and Explorer has no request to
/// SecondExplorer.</item>
/// <item>Administrator follows ThirdExplorer, who does not follow back.</item>
/// <item>ThirdExplorer follows SecondExplorer, who does not follow back.</item>
/// <item>ThirdExplorer and Explorer have requests to each other awaiting an answer, and neither follows the other.</item>
/// <item>FourthExplorer already follows ThirdExplorer, and FourthExplorer's request to ThirdExplorer is still
/// awaiting an answer: the state an acceptance leaves when it writes the follow but fails to delete the request.</item>
/// </list>
/// The well-known users and ThirdExplorer have no identity record, so their email is unknown. The pairs below
/// use the demo explorers that the Identity module creates in Development, so their email is known:
/// <list type="bullet">
/// <item>DemoExplorer follows SecondDemoExplorer, who does not follow back.</item>
/// <item>DemoExplorer has a request to ThirdDemoExplorer awaiting an answer.</item>
/// <item>ThirdExplorer follows DemoExplorer and SecondDemoExplorer, neither of whom follows back; with
/// ThirdExplorer's follow of SecondExplorer they give the story viewing tests a follower of three users.</item>
/// <item>SecondDemoExplorer and ThirdDemoExplorer follow each other, so they can invite each other to a trip.</item>
/// </list>
/// </summary>
internal static class FollowSeed
{
    /// <summary>
    /// A fourth user only this module's tests know. <see cref="WellKnownUsers"/> is platform-owned and has
    /// three users; feature modules store users as plain IDs, so this one needs no identity record.
    /// </summary>
    public static readonly Guid ThirdExplorer = Guid.Parse("00000000-0000-0000-0000-000000000004");

    /// <summary>
    /// A fifth user only this module's tests know, for the interrupted acceptance, so that no other
    /// user's lists change.
    /// </summary>
    public static readonly Guid FourthExplorer = Guid.Parse("00000000-0000-0000-0000-000000000005");

    /// <summary>
    /// Demo explorers created by the Identity module at startup in Development, so the Identity
    /// contract knows their email.
    /// </summary>
    public static readonly Guid DemoExplorer = BlogSeed.IdentityDemoExplorer;
    public const string DemoExplorerEmail = BlogSeed.IdentityDemoExplorerEmail;
    public static readonly Guid SecondDemoExplorer = Guid.Parse("20000000-0000-0000-0000-000000000002");
    public const string SecondDemoExplorerEmail = "explorer2@explorer.dev";
    public static readonly Guid ThirdDemoExplorer = Guid.Parse("20000000-0000-0000-0000-000000000003");
    public const string ThirdDemoExplorerEmail = "explorer3@explorer.dev";

    public static readonly Follow AdministratorFollowsSecondExplorer =
        new(WellKnownUsers.Administrator, WellKnownUsers.SecondExplorer);

    public static readonly Follow SecondExplorerFollowsAdministrator =
        new(WellKnownUsers.SecondExplorer, WellKnownUsers.Administrator);

    public static readonly Follow AdministratorFollowsThirdExplorer =
        new(WellKnownUsers.Administrator, ThirdExplorer);

    public static readonly Follow ThirdExplorerFollowsSecondExplorer =
        new(ThirdExplorer, WellKnownUsers.SecondExplorer);

    public static readonly Follow ThirdExplorerFollowsDemoExplorer =
        new(ThirdExplorer, DemoExplorer);

    public static readonly Follow ThirdExplorerFollowsSecondDemoExplorer =
        new(ThirdExplorer, SecondDemoExplorer);

    public static readonly Follow DemoExplorerFollowsSecondDemoExplorer =
        new(DemoExplorer, SecondDemoExplorer);

    public static readonly Follow SecondDemoExplorerFollowsThirdDemoExplorer =
        new(SecondDemoExplorer, ThirdDemoExplorer);

    public static readonly Follow ThirdDemoExplorerFollowsSecondDemoExplorer =
        new(ThirdDemoExplorer, SecondDemoExplorer);

    public static readonly Follow FourthExplorerFollowsThirdExplorerWithRequestStillPending =
        new(FourthExplorer, ThirdExplorer);

    public static Follow[] All =>
    [
        AdministratorFollowsSecondExplorer,
        SecondExplorerFollowsAdministrator,
        AdministratorFollowsThirdExplorer,
        ThirdExplorerFollowsSecondExplorer,
        DemoExplorerFollowsSecondDemoExplorer,
        FourthExplorerFollowsThirdExplorerWithRequestStillPending,
        ThirdExplorerFollowsDemoExplorer,
        ThirdExplorerFollowsSecondDemoExplorer,
        SecondDemoExplorerFollowsThirdDemoExplorer,
        ThirdDemoExplorerFollowsSecondDemoExplorer
    ];
}

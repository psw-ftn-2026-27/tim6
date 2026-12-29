using Shared.Tests;

namespace Social.Tests.Integration.Seeds;

/// <summary>
/// ThirdDemoExplorer is the tourist of the audience tests. With <see cref="TourExecutionSeed"/> and
/// <see cref="DeclinedAudienceOfferSeed"/> the tourist has:
/// <list type="bullet">
/// <item>open offers from DemoExplorer (two completed tours) and from ThirdExplorer (one completed tour),</item>
/// <item>an active membership in SecondDemoExplorer's audience, whose tour the tourist completed,</item>
/// <item>a membership in SecondExplorer's audience that the tourist left, and an offer from SecondExplorer
/// that the tourist declined.</item>
/// </list>
/// Explorer is an active member of DemoExplorer's audience, so another tourist's membership exists too.
/// FourthExplorer has no other connection with DemoExplorer, whose audience FourthExplorer is in, nor
/// with SecondDemoExplorer, who is in FourthExplorer's audience, so only the audience lets them message each other.
/// SecondDemoExplorer's own audience has only ThirdDemoExplorer, which the audience analytics tests rely on.
/// SecondExplorer is the author of the audience analytics tests. Besides ThirdDemoExplorer, who left, the audience has
/// two active members: Explorer, who completed four of the author's tours, and SecondDemoExplorer, who completed one.
/// The aggregate is written as <c>Domain.Audiences.AudienceMembership</c> because inside
/// <c>Social.Tests.Integration</c> its simple name means the test folder's namespace.
/// </summary>
internal static class AudienceMembershipSeed
{
    public static readonly Domain.Audiences.AudienceMembership ThirdDemoExplorerInSecondDemoExplorersAudience;
    public static readonly Domain.Audiences.AudienceMembership ThirdDemoExplorerLeftSecondExplorersAudience;
    public static readonly Domain.Audiences.AudienceMembership ExplorerInDemoExplorersAudience;
    public static readonly Domain.Audiences.AudienceMembership FourthExplorerInDemoExplorersAudience;
    public static readonly Domain.Audiences.AudienceMembership SecondDemoExplorerInFourthExplorersAudience;
    public static readonly Domain.Audiences.AudienceMembership ExplorerInSecondExplorersAudience;
    public static readonly Domain.Audiences.AudienceMembership SecondDemoExplorerInSecondExplorersAudience;

    static AudienceMembershipSeed()
    {
        ThirdDemoExplorerInSecondDemoExplorersAudience = new(FollowSeed.ThirdDemoExplorer, FollowSeed.SecondDemoExplorer, TourSeed.PublishedRiverIslands.Id);

        ThirdDemoExplorerLeftSecondExplorersAudience = new(FollowSeed.ThirdDemoExplorer, WellKnownUsers.SecondExplorer, TourSeed.PublishedForestTrail.Id);
        ThirdDemoExplorerLeftSecondExplorersAudience.Leave();

        ExplorerInDemoExplorersAudience = new(WellKnownUsers.Explorer, FollowSeed.DemoExplorer, TourSeed.PublishedOldCrafts.Id);

        FourthExplorerInDemoExplorersAudience = new(FollowSeed.FourthExplorer, FollowSeed.DemoExplorer, TourSeed.PublishedOldCrafts.Id);

        SecondDemoExplorerInFourthExplorersAudience = new(FollowSeed.SecondDemoExplorer, FollowSeed.FourthExplorer, TourSeed.PublishedNightSky.Id);

        ExplorerInSecondExplorersAudience = new(WellKnownUsers.Explorer, WellKnownUsers.SecondExplorer, TourSeed.PublishedMonasteries.Id);

        SecondDemoExplorerInSecondExplorersAudience = new(FollowSeed.SecondDemoExplorer, WellKnownUsers.SecondExplorer, TourSeed.PublishedForestTrail.Id);
    }

    public static Domain.Audiences.AudienceMembership[] All => [ThirdDemoExplorerInSecondDemoExplorersAudience, ThirdDemoExplorerLeftSecondExplorersAudience, ExplorerInDemoExplorersAudience,
        FourthExplorerInDemoExplorersAudience, SecondDemoExplorerInFourthExplorersAudience,
        ExplorerInSecondExplorersAudience, SecondDemoExplorerInSecondExplorersAudience];
}

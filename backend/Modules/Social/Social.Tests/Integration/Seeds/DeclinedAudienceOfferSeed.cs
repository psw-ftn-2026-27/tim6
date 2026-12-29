using Shared.Tests;
using Social.Domain.Audiences;

namespace Social.Tests.Integration.Seeds;

/// <summary>
/// The declined offer comes from the tourist's only completion of a SecondExplorer's tour, so
/// SecondExplorer has no open offer for ThirdDemoExplorer.
/// </summary>
internal static class DeclinedAudienceOfferSeed
{
    public static readonly DeclinedAudienceOffer ThirdDemoExplorerDeclinedSecondExplorer =
        new(FollowSeed.ThirdDemoExplorer, WellKnownUsers.SecondExplorer, TourExecutionSeed.ThirdDemoExplorersCompletedForestTrail.EndedAt!.Value);

    public static DeclinedAudienceOffer[] All => [ThirdDemoExplorerDeclinedSecondExplorer];
}

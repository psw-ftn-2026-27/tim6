using Shared.Tests;
using Social.Domain.DismissedRecommendations;

namespace Social.Tests.Integration.Seeds;

/// <summary>
/// Administrator shares <see cref="ClubSeed.ClubWithTwoModeratorsAndDemoExplorerAsPlainMember"/> with Explorer,
/// SecondExplorer and the demo explorer. Administrator already follows SecondExplorer (<see cref="FollowSeed"/>)
/// and has dismissed Explorer here, so the demo explorer is the only member still recommended to Administrator.
/// </summary>
internal static class DismissedRecommendationSeed
{
    public static readonly DismissedRecommendation AdministratorDismissedExplorer =
        new(WellKnownUsers.Administrator, WellKnownUsers.Explorer);

    public static DismissedRecommendation[] All => [AdministratorDismissedExplorer];
}

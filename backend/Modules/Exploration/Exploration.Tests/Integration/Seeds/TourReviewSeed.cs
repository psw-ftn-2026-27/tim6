using Exploration.Domain.TourReviews;
using Shared.Tests;

namespace Exploration.Tests.Integration.Seeds;

internal static class TourReviewSeed
{
    public static readonly TourReview SecondExplorersMonasteriesReview = new(
        TourSeed.PublishedMonasteries.Id,
        WellKnownUsers.SecondExplorer,
        4,
        "Krušedol je bio vrhunac ture.",
        ["/api/shared/images/krusedol-recenzija.jpg"],
        TourExecutionSeed.SecondExplorersCompletedMonasteries.CompletionPercentage);

    public static TourReview[] All => [SecondExplorersMonasteriesReview];
}

using Exploration.Domain.TourReviews;
using Shared.Tests;

namespace Exploration.Tests.Integration.Seeds;

internal static class TourReviewSeed
{
    public static readonly Guid IdentityDemoExplorer = Guid.Parse("20000000-0000-0000-0000-000000000001");
    public const string IdentityDemoExplorerEmail = "explorer1@explorer.dev";

    public static readonly TourReview SecondExplorersMonasteriesReview = new(
        TourSeed.PublishedMonasteries.Id,
        WellKnownUsers.SecondExplorer,
        4,
        "Krušedol je bio vrhunac ture.",
        ["/api/shared/images/krusedol-recenzija.jpg"],
        TourExecutionSeed.SecondExplorersCompletedMonasteries.CompletionPercentage,
        DateTime.UtcNow.AddDays(-3));

    public static readonly TourReview MixedExplorersMonasteriesReview = new(
        TourSeed.PublishedMonasteries.Id,
        TourExecutionSeed.ExplorerWithCompletedAbandonedAndActiveExecutions,
        5,
        "Odlična tura, vodič je sjajno pričao o istoriji manastira.",
        [],
        TourExecutionSeed.MixedExplorersCompletedMonasteries.CompletionPercentage,
        DateTime.UtcNow.AddDays(-2));

    public static readonly TourReview RepeatingExplorersMonasteriesReview = new(
        TourSeed.PublishedMonasteries.Id,
        TourExecutionSeed.ExplorerWhoCompletedATourTwice,
        4,
        "Prošao sam je dva puta i drugi put mi se još više dopala.",
        ["/api/shared/images/grgeteg-recenzija.jpg", "/api/shared/images/hopovo-recenzija.jpg"],
        TourExecutionSeed.RepeatingExplorersSecondCompletedMonasteries.CompletionPercentage,
        DateTime.UtcNow.AddDays(-1));

    public static readonly TourReview IdentityDemoExplorersMonasteriesReview = new(
        TourSeed.PublishedMonasteries.Id,
        IdentityDemoExplorer,
        2,
        "Previše vožnje između manastira za moj ukus.",
        [],
        50,
        DateTime.UtcNow.AddDays(-4));

    public static readonly TourReview SecondExplorersVineyardsReview = new(
        TourSeed.PublishedVineyards.Id,
        WellKnownUsers.SecondExplorer,
        1,
        "Odustao sam posle prvog podruma.",
        [],
        TourExecutionSeed.SecondExplorersAbandonedVineyards.CompletionPercentage,
        DateTime.UtcNow.AddDays(-5));

    public static TourReview[] All =>
    [
        SecondExplorersMonasteriesReview,
        MixedExplorersMonasteriesReview,
        RepeatingExplorersMonasteriesReview,
        IdentityDemoExplorersMonasteriesReview,
        SecondExplorersVineyardsReview
    ];
}

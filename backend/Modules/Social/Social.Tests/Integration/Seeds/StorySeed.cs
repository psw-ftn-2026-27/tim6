using Shared.Tests;
using Social.Domain.Stories;

namespace Social.Tests.Integration.Seeds;

internal static class StorySeed
{
    public static readonly Story ExplorersActiveMonasteriesStory = new(WellKnownUsers.Explorer, "/api/shared/images/krusedol.jpg", new StoryReference(StoryReferenceType.Tour, TourSeed.PublishedMonasteries.Id, TourSeed.PublishedMonasteries.Name), DateTime.UtcNow.AddHours(-1));
    public static readonly Story ExplorersExpiredVineyardsStory = new(WellKnownUsers.Explorer, "/api/shared/images/podrum.jpg", new StoryReference(StoryReferenceType.Tour, TourSeed.PublishedVineyards.Id, TourSeed.PublishedVineyards.Name), DateTime.UtcNow.AddDays(-2));
    public static readonly Story SecondExplorersActiveVineyardsStory = new(WellKnownUsers.SecondExplorer, "/api/shared/images/karlovci-trg.jpg", new StoryReference(StoryReferenceType.Tour, TourSeed.PublishedVineyards.Id, TourSeed.PublishedVineyards.Name), DateTime.UtcNow.AddHours(-2));
    public static readonly Story ExplorersExpiredHighlightedRiverbankStory;
    public static readonly Story SecondExplorersExpiredHighlightedMonasteriesStory;

    static StorySeed()
    {
        ExplorersExpiredHighlightedRiverbankStory = new(WellKnownUsers.Explorer, "/api/shared/images/kej.jpg", new StoryReference(StoryReferenceType.Blog, BlogSeed.PublishedRiverbank.Id, BlogSeed.PublishedRiverbank.Title), DateTime.UtcNow.AddDays(-3));
        ExplorersExpiredHighlightedRiverbankStory.MarkAsHighlight(WellKnownUsers.Explorer);
        SecondExplorersExpiredHighlightedMonasteriesStory = new(WellKnownUsers.SecondExplorer, "/api/shared/images/manastir.jpg", new StoryReference(StoryReferenceType.Tour, TourSeed.PublishedMonasteries.Id, TourSeed.PublishedMonasteries.Name), DateTime.UtcNow.AddDays(-4));
        SecondExplorersExpiredHighlightedMonasteriesStory.MarkAsHighlight(WellKnownUsers.SecondExplorer);
    }

    public static Story[] All => [ExplorersActiveMonasteriesStory, ExplorersExpiredVineyardsStory, SecondExplorersActiveVineyardsStory, ExplorersExpiredHighlightedRiverbankStory, SecondExplorersExpiredHighlightedMonasteriesStory];
}

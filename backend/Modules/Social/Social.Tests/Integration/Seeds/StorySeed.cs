using Shared.Tests;
using Social.Domain.Stories;

namespace Social.Tests.Integration.Seeds;

internal static class StorySeed
{
    public static readonly Story ExplorersActiveMonasteriesStory = new(WellKnownUsers.Explorer, "/api/shared/images/krusedol.jpg", new StoryReference(StoryReferenceType.Tour, TourSeed.PublishedMonasteries.Id, TourSeed.PublishedMonasteries.Name), DateTime.UtcNow.AddHours(-1));
    public static readonly Story ExplorersExpiredVineyardsStory = new(WellKnownUsers.Explorer, "/api/shared/images/podrum.jpg", new StoryReference(StoryReferenceType.Tour, TourSeed.PublishedVineyards.Id, TourSeed.PublishedVineyards.Name), DateTime.UtcNow.AddDays(-2));
    public static readonly Story SecondExplorersActiveVineyardsStory = new(WellKnownUsers.SecondExplorer, "/api/shared/images/karlovci-trg.jpg", new StoryReference(StoryReferenceType.Tour, TourSeed.PublishedVineyards.Id, TourSeed.PublishedVineyards.Name), DateTime.UtcNow.AddHours(-2));
    public static readonly Story SecondDemoExplorersExpiredVineyardsStory = new(FollowSeed.SecondDemoExplorer, "/api/shared/images/vinograd.jpg", new StoryReference(StoryReferenceType.Tour, TourSeed.PublishedVineyards.Id, TourSeed.PublishedVineyards.Name), DateTime.UtcNow.AddDays(-2));
    public static readonly Story ExplorersExpiredHighlightedRiverbankStory;
    public static readonly Story SecondExplorersExpiredHighlightedMonasteriesStory;
    public static readonly Story SecondExplorersEarlierActiveMonasteriesStoryViewedAndLikedByThirdExplorer;
    public static readonly Story DemoExplorersActiveMonasteriesStoryViewedByThirdExplorer;
    public static readonly Story ExplorersEarlierActiveVineyardsStoryViewedByFourUsersAndLikedByTwo;
    public static readonly Story ExplorersExpiredMonasteriesStoryViewedBySecondDemoExplorerWhoDoesNotFollow;

    static StorySeed()
    {
        ExplorersEarlierActiveVineyardsStoryViewedByFourUsersAndLikedByTwo = new(WellKnownUsers.Explorer, "/api/shared/images/karlovci.jpg", new StoryReference(StoryReferenceType.Tour, TourSeed.PublishedVineyards.Id, TourSeed.PublishedVineyards.Name), DateTime.UtcNow.AddHours(-3));
        ExplorersEarlierActiveVineyardsStoryViewedByFourUsersAndLikedByTwo.RecordView(FollowSeed.DemoExplorer, DateTime.UtcNow.AddMinutes(-170));
        ExplorersEarlierActiveVineyardsStoryViewedByFourUsersAndLikedByTwo.RecordView(FollowSeed.SecondDemoExplorer, DateTime.UtcNow.AddMinutes(-160));
        ExplorersEarlierActiveVineyardsStoryViewedByFourUsersAndLikedByTwo.RecordView(FollowSeed.ThirdDemoExplorer, DateTime.UtcNow.AddMinutes(-150));
        ExplorersEarlierActiveVineyardsStoryViewedByFourUsersAndLikedByTwo.RecordView(FollowSeed.ThirdExplorer, DateTime.UtcNow.AddMinutes(-140));
        ExplorersEarlierActiveVineyardsStoryViewedByFourUsersAndLikedByTwo.Like(FollowSeed.ThirdDemoExplorer, DateTime.UtcNow.AddMinutes(-130));
        ExplorersEarlierActiveVineyardsStoryViewedByFourUsersAndLikedByTwo.Like(FollowSeed.DemoExplorer, DateTime.UtcNow.AddMinutes(-120));
        ExplorersExpiredMonasteriesStoryViewedBySecondDemoExplorerWhoDoesNotFollow = new(WellKnownUsers.Explorer, "/api/shared/images/jazak.jpg", new StoryReference(StoryReferenceType.Tour, TourSeed.PublishedMonasteries.Id, TourSeed.PublishedMonasteries.Name), DateTime.UtcNow.AddDays(-2));
        ExplorersExpiredMonasteriesStoryViewedBySecondDemoExplorerWhoDoesNotFollow.RecordView(FollowSeed.SecondDemoExplorer, DateTime.UtcNow.AddDays(-2).AddHours(1));

        ExplorersExpiredHighlightedRiverbankStory = new(WellKnownUsers.Explorer, "/api/shared/images/kej.jpg", new StoryReference(StoryReferenceType.Blog, BlogSeed.PublishedRiverbank.Id, BlogSeed.PublishedRiverbank.Title), DateTime.UtcNow.AddDays(-3));
        ExplorersExpiredHighlightedRiverbankStory.MarkAsHighlight(WellKnownUsers.Explorer);
        SecondExplorersExpiredHighlightedMonasteriesStory = new(WellKnownUsers.SecondExplorer, "/api/shared/images/manastir.jpg", new StoryReference(StoryReferenceType.Tour, TourSeed.PublishedMonasteries.Id, TourSeed.PublishedMonasteries.Name), DateTime.UtcNow.AddDays(-4));
        SecondExplorersExpiredHighlightedMonasteriesStory.MarkAsHighlight(WellKnownUsers.SecondExplorer);
        SecondExplorersEarlierActiveMonasteriesStoryViewedAndLikedByThirdExplorer = new(WellKnownUsers.SecondExplorer, "/api/shared/images/hopovo.jpg", new StoryReference(StoryReferenceType.Tour, TourSeed.PublishedMonasteries.Id, TourSeed.PublishedMonasteries.Name), DateTime.UtcNow.AddHours(-5));
        SecondExplorersEarlierActiveMonasteriesStoryViewedAndLikedByThirdExplorer.RecordView(FollowSeed.ThirdExplorer, DateTime.UtcNow);
        SecondExplorersEarlierActiveMonasteriesStoryViewedAndLikedByThirdExplorer.Like(FollowSeed.ThirdExplorer, DateTime.UtcNow);
        DemoExplorersActiveMonasteriesStoryViewedByThirdExplorer = new(FollowSeed.DemoExplorer, "/api/shared/images/krusedol-porta.jpg", new StoryReference(StoryReferenceType.Tour, TourSeed.PublishedMonasteries.Id, TourSeed.PublishedMonasteries.Name), DateTime.UtcNow.AddMinutes(-30));
        DemoExplorersActiveMonasteriesStoryViewedByThirdExplorer.RecordView(FollowSeed.ThirdExplorer, DateTime.UtcNow);
    }

    public static Story[] All => [ExplorersActiveMonasteriesStory, ExplorersExpiredVineyardsStory, SecondExplorersActiveVineyardsStory, ExplorersExpiredHighlightedRiverbankStory, SecondExplorersExpiredHighlightedMonasteriesStory,
        SecondExplorersEarlierActiveMonasteriesStoryViewedAndLikedByThirdExplorer, DemoExplorersActiveMonasteriesStoryViewedByThirdExplorer, SecondDemoExplorersExpiredVineyardsStory,
        ExplorersEarlierActiveVineyardsStoryViewedByFourUsersAndLikedByTwo, ExplorersExpiredMonasteriesStoryViewedBySecondDemoExplorerWhoDoesNotFollow];
}

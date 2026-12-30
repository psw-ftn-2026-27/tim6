using Shared.Tests;
using Social.Domain.Audiences;

namespace Social.Tests.Integration.Seeds;

/// <summary>
/// SecondExplorer is the author of the announcement tests, with two announcements:
/// <list type="bullet">
/// <item><see cref="SecondExplorersForestTrail"/>, the newer one, with four recipients. ThirdDemoExplorer read it
/// and completed the tour, FourthExplorer read it and only started the tour, DemoExplorer only read it, and
/// SecondDemoExplorer completed the tour without reading it.</item>
/// <item><see cref="SecondExplorersOldRailway"/>, the older one, about a tour that is no longer published.</item>
/// </list>
/// SecondDemoExplorer's announcement is there so another author's announcement exists too. The recipients are the
/// members at the moment of sending, so they need not match the current memberships in <see cref="AudienceMembershipSeed"/>.
/// DemoExplorer has no announcement, so the tests announce DemoExplorer's tours.
/// </summary>
internal static class AudienceAnnouncementSeed
{
    public static readonly AudienceAnnouncement SecondExplorersForestTrail = new(
        WellKnownUsers.SecondExplorer, TourSeed.PublishedForestTrail.Id, "Pođite na stazu kroz Stražilovo.",
        DateTime.UtcNow.AddMinutes(-60),
        [
            new AnnouncementRecipient(FollowSeed.ThirdDemoExplorer, ConversationSeed.ReadForestTrailMessageToThirdDemoExplorer.Id),
            new AnnouncementRecipient(FollowSeed.FourthExplorer, ConversationSeed.ReadForestTrailMessageToFourthExplorer.Id),
            new AnnouncementRecipient(FollowSeed.DemoExplorer, ConversationSeed.ReadForestTrailMessageToDemoExplorer.Id),
            new AnnouncementRecipient(FollowSeed.SecondDemoExplorer, ConversationSeed.UnreadForestTrailMessageToSecondDemoExplorer.Id)
        ]);

    public static readonly AudienceAnnouncement SecondExplorersOldRailway = new(
        WellKnownUsers.SecondExplorer, TourSeed.ArchivedOldRailway.Id, "Pođite starom prugom.",
        DateTime.UtcNow.AddDays(-2),
        [new AnnouncementRecipient(FollowSeed.ThirdDemoExplorer, ConversationSeed.OldRailwayMessageToThirdDemoExplorer.Id)]);

    public static readonly AudienceAnnouncement SecondDemoExplorersRiverIslands = new(
        FollowSeed.SecondDemoExplorer, TourSeed.PublishedRiverIslands.Id, "Obiđite dunavske ade.",
        DateTime.UtcNow.AddMinutes(-60),
        [new AnnouncementRecipient(FollowSeed.ThirdDemoExplorer, ConversationSeed.RiverIslandsMessageToThirdDemoExplorer.Id)]);

    public static AudienceAnnouncement[] All =>
        [SecondExplorersForestTrail, SecondExplorersOldRailway, SecondDemoExplorersRiverIslands];
}

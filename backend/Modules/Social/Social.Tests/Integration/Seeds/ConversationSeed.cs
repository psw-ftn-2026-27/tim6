using Shared.Domain.Conversations;
using Shared.Tests;

namespace Social.Tests.Integration.Seeds;

/// <summary>
/// Explorer and SecondExplorer share a club, so they can message each other in <see cref="Direct"/>.
/// Explorer and ThirdExplorer have no connection, so <see cref="WithDeletedLastMessage"/> can only be read.
/// The conversations without Explorer hold the messages of the announcements in <see cref="AudienceAnnouncementSeed"/>.
/// </summary>
internal static class ConversationSeed
{
    public static readonly Conversation Direct = Conversation.CreateDirect(
        WellKnownUsers.Explorer, WellKnownUsers.SecondExplorer);
    public static readonly ChatMessage ExplorersMessage = Direct.CreateMessage(
        WellKnownUsers.Explorer, "Pozdrav iz direktnog razgovora.", DateTime.UtcNow.AddMinutes(-2));
    public static readonly ChatMessage SecondExplorersMessage = Direct.CreateMessage(
        WellKnownUsers.SecondExplorer, "Odgovor iz direktnog razgovora.", DateTime.UtcNow.AddMinutes(-1));
    public static readonly Conversation WithDeletedLastMessage = Conversation.CreateDirect(
        WellKnownUsers.Explorer, FollowSeed.ThirdExplorer);
    public static readonly ChatMessage ThirdExplorersReadMessage;
    public static readonly ChatMessage ExplorersUnreadMessageToThirdExplorer;
    public static readonly ChatMessage ThirdExplorersUnreadMessage;
    public static readonly ChatMessage ThirdExplorersDeletedLastMessage;
    public static readonly ChatMessage ExplorersMessageWithPublishedTour;
    public static readonly ChatMessage ExplorersMessageWithPublishedBlog;
    public static readonly ChatMessage ExplorersMessageWithArchivedTour;
    public static readonly ChatMessage ExplorersMessageWithArchivedBlog;
    public static readonly Conversation WithoutMessages = Conversation.CreateDirect(
        WellKnownUsers.Explorer, FollowSeed.DemoExplorer);
    public static readonly Conversation SecondExplorerWithThirdDemoExplorer = Conversation.CreateDirect(
        WellKnownUsers.SecondExplorer, FollowSeed.ThirdDemoExplorer);
    public static readonly ChatMessage ReadForestTrailMessageToThirdDemoExplorer;
    public static readonly Conversation SecondExplorerWithFourthExplorer = Conversation.CreateDirect(
        WellKnownUsers.SecondExplorer, FollowSeed.FourthExplorer);
    public static readonly ChatMessage ReadForestTrailMessageToFourthExplorer;
    public static readonly Conversation SecondExplorerWithDemoExplorer = Conversation.CreateDirect(
        WellKnownUsers.SecondExplorer, FollowSeed.DemoExplorer);
    public static readonly ChatMessage ReadForestTrailMessageToDemoExplorer;
    public static readonly Conversation SecondExplorerWithSecondDemoExplorer = Conversation.CreateDirect(
        WellKnownUsers.SecondExplorer, FollowSeed.SecondDemoExplorer);
    public static readonly ChatMessage UnreadForestTrailMessageToSecondDemoExplorer;
    public static readonly ChatMessage OldRailwayMessageToThirdDemoExplorer;
    public static readonly Conversation SecondDemoExplorerWithThirdDemoExplorer = Conversation.CreateDirect(
        FollowSeed.SecondDemoExplorer, FollowSeed.ThirdDemoExplorer);
    public static readonly ChatMessage RiverIslandsMessageToThirdDemoExplorer;

    static ConversationSeed()
    {
        ThirdExplorersReadMessage = WithDeletedLastMessage.CreateMessage(
            FollowSeed.ThirdExplorer, "Da li ideš na turu?", DateTime.UtcNow.AddMinutes(-20));
        ThirdExplorersReadMessage.MarkAsRead(WellKnownUsers.Explorer, DateTime.UtcNow.AddMinutes(-19));
        ExplorersUnreadMessageToThirdExplorer = WithDeletedLastMessage.CreateMessage(
            WellKnownUsers.Explorer, "Idem u subotu.", DateTime.UtcNow.AddMinutes(-18));
        ThirdExplorersUnreadMessage = WithDeletedLastMessage.CreateMessage(
            FollowSeed.ThirdExplorer, "Vidimo se na polasku.", DateTime.UtcNow.AddMinutes(-17));
        ThirdExplorersDeletedLastMessage = WithDeletedLastMessage.CreateMessage(
            FollowSeed.ThirdExplorer, "Pogrešna poruka.", DateTime.UtcNow.AddMinutes(-16));
        ThirdExplorersDeletedLastMessage.Delete(DateTime.UtcNow.AddMinutes(-15));

        ExplorersMessageWithPublishedTour = WithDeletedLastMessage.CreateMessage(
            WellKnownUsers.Explorer, "Pogledaj ovu turu.", DateTime.UtcNow.AddMinutes(-30),
            new MessageAttachment(MessageAttachmentType.Tour, TourSeed.PublishedNightSky.Id));
        ExplorersMessageWithPublishedBlog = WithDeletedLastMessage.CreateMessage(
            WellKnownUsers.Explorer, "Pogledaj ovaj blog.", DateTime.UtcNow.AddMinutes(-29),
            new MessageAttachment(MessageAttachmentType.Blog, BlogSeed.PublishedRiverbank.Id));
        ExplorersMessageWithArchivedTour = WithDeletedLastMessage.CreateMessage(
            WellKnownUsers.Explorer, "Ova tura je bila odlična.", DateTime.UtcNow.AddMinutes(-28),
            new MessageAttachment(MessageAttachmentType.Tour, TourSeed.ArchivedOldRailway.Id));
        ExplorersMessageWithArchivedBlog = WithDeletedLastMessage.CreateMessage(
            WellKnownUsers.Explorer, "Ovaj blog je bio odličan.", DateTime.UtcNow.AddMinutes(-27),
            new MessageAttachment(MessageAttachmentType.Blog, BlogSeed.ArchivedLakeTrip.Id));

        ReadForestTrailMessageToThirdDemoExplorer = SecondExplorerWithThirdDemoExplorer.CreateMessage(
            WellKnownUsers.SecondExplorer, "Pođite na stazu kroz Stražilovo.", DateTime.UtcNow.AddMinutes(-60),
            new MessageAttachment(MessageAttachmentType.Tour, TourSeed.PublishedForestTrail.Id));
        ReadForestTrailMessageToThirdDemoExplorer.MarkAsRead(FollowSeed.ThirdDemoExplorer, DateTime.UtcNow.AddMinutes(-50));

        ReadForestTrailMessageToFourthExplorer = SecondExplorerWithFourthExplorer.CreateMessage(
            WellKnownUsers.SecondExplorer, "Pođite na stazu kroz Stražilovo.", DateTime.UtcNow.AddMinutes(-60),
            new MessageAttachment(MessageAttachmentType.Tour, TourSeed.PublishedForestTrail.Id));
        ReadForestTrailMessageToFourthExplorer.MarkAsRead(FollowSeed.FourthExplorer, DateTime.UtcNow.AddMinutes(-50));

        ReadForestTrailMessageToDemoExplorer = SecondExplorerWithDemoExplorer.CreateMessage(
            WellKnownUsers.SecondExplorer, "Pođite na stazu kroz Stražilovo.", DateTime.UtcNow.AddMinutes(-60),
            new MessageAttachment(MessageAttachmentType.Tour, TourSeed.PublishedForestTrail.Id));
        ReadForestTrailMessageToDemoExplorer.MarkAsRead(FollowSeed.DemoExplorer, DateTime.UtcNow.AddMinutes(-50));

        UnreadForestTrailMessageToSecondDemoExplorer = SecondExplorerWithSecondDemoExplorer.CreateMessage(
            WellKnownUsers.SecondExplorer, "Pođite na stazu kroz Stražilovo.", DateTime.UtcNow.AddMinutes(-60),
            new MessageAttachment(MessageAttachmentType.Tour, TourSeed.PublishedForestTrail.Id));

        OldRailwayMessageToThirdDemoExplorer = SecondExplorerWithThirdDemoExplorer.CreateMessage(
            WellKnownUsers.SecondExplorer, "Pođite starom prugom.", DateTime.UtcNow.AddDays(-2),
            new MessageAttachment(MessageAttachmentType.Tour, TourSeed.ArchivedOldRailway.Id));

        RiverIslandsMessageToThirdDemoExplorer = SecondDemoExplorerWithThirdDemoExplorer.CreateMessage(
            FollowSeed.SecondDemoExplorer, "Obiđite dunavske ade.", DateTime.UtcNow.AddMinutes(-60),
            new MessageAttachment(MessageAttachmentType.Tour, TourSeed.PublishedRiverIslands.Id));
    }

    public static object[] All => [Direct, ExplorersMessage, SecondExplorersMessage,
        WithDeletedLastMessage, ThirdExplorersReadMessage, ExplorersUnreadMessageToThirdExplorer,
        ThirdExplorersUnreadMessage, ThirdExplorersDeletedLastMessage, WithoutMessages,
        ExplorersMessageWithPublishedTour, ExplorersMessageWithPublishedBlog,
        ExplorersMessageWithArchivedTour, ExplorersMessageWithArchivedBlog,
        SecondExplorerWithThirdDemoExplorer, ReadForestTrailMessageToThirdDemoExplorer,
        SecondExplorerWithFourthExplorer, ReadForestTrailMessageToFourthExplorer,
        SecondExplorerWithDemoExplorer, ReadForestTrailMessageToDemoExplorer,
        SecondExplorerWithSecondDemoExplorer, UnreadForestTrailMessageToSecondDemoExplorer,
        OldRailwayMessageToThirdDemoExplorer, SecondDemoExplorerWithThirdDemoExplorer,
        RiverIslandsMessageToThirdDemoExplorer];
}

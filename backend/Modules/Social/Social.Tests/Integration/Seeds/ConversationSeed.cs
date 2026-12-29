using Shared.Domain.Conversations;
using Shared.Tests;

namespace Social.Tests.Integration.Seeds;

/// <summary>
/// Explorer and SecondExplorer share a club, so they can message each other in <see cref="Direct"/>.
/// Explorer and ThirdExplorer have no connection, so <see cref="WithDeletedLastMessage"/> can only be read.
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
    }

    public static object[] All => [Direct, ExplorersMessage, SecondExplorersMessage,
        WithDeletedLastMessage, ThirdExplorersReadMessage, ExplorersUnreadMessageToThirdExplorer,
        ThirdExplorersUnreadMessage, ThirdExplorersDeletedLastMessage, WithoutMessages,
        ExplorersMessageWithPublishedTour, ExplorersMessageWithPublishedBlog,
        ExplorersMessageWithArchivedTour, ExplorersMessageWithArchivedBlog];
}

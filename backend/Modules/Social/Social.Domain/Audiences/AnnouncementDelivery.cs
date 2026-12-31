using Shared.Domain.Conversations;

namespace Social.Domain.Audiences;

/// <summary>
/// Everything one announcement creates: the announcement, the conversations that were missing, and one
/// message for each recipient.
/// </summary>
public sealed record AnnouncementDelivery(
    AudienceAnnouncement Announcement,
    List<Conversation> NewConversations,
    List<ChatMessage> Messages);

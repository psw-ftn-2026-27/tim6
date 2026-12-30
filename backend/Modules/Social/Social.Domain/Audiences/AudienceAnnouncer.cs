using Shared.Domain.Conversations;
using Shared.Domain.Exceptions;

namespace Social.Domain.Audiences;

/// <summary>
/// Announces a tour to an author's audience. The rules look at the tour, the previous announcements, the
/// memberships and the conversations together, so they do not fit into the announcement alone.
/// </summary>
public sealed class AudienceAnnouncer
{
    /// <summary>
    /// The tour is null when it is not published.
    /// </summary>
    public AnnouncementDelivery Announce(
        Guid authorId,
        PublishedTour? tour,
        string text,
        List<AudienceMembership> memberships,
        List<AudienceAnnouncement> previousAnnouncements,
        List<Conversation> conversations,
        DateTime now)
    {
        if (tour is null || tour.AuthorId != authorId)
        {
            throw new DomainException("You can announce only your own published tour.");
        }

        if (previousAnnouncements.Any(announcement => announcement.TourId == tour.TourId))
        {
            throw new DomainException("This tour has already been announced.");
        }

        var memberIds = memberships
            .Where(membership => membership.AuthorId == authorId && membership.LeftAt is null)
            .Select(membership => membership.TouristId)
            .ToList();
        if (memberIds.Count == 0)
        {
            throw new DomainException("You do not have an audience to send the announcement to yet.");
        }

        return Deliver(authorId, tour.TourId, text, memberIds, conversations, now);
    }

    private static AnnouncementDelivery Deliver(
        Guid authorId,
        Guid tourId,
        string text,
        List<Guid> memberIds,
        List<Conversation> conversations,
        DateTime now)
    {
        var newConversations = new List<Conversation>();
        var messages = new List<ChatMessage>();
        var recipients = new List<AnnouncementRecipient>();

        foreach (var memberId in memberIds)
        {
            var conversation = FindDirect(conversations, authorId, memberId);
            if (conversation is null)
            {
                conversation = Conversation.CreateDirect(authorId, memberId);
                newConversations.Add(conversation);
            }

            // Each message owns its attachment, so the attachment is created anew for every message.
            var attachment = new MessageAttachment(MessageAttachmentType.Tour, tourId);
            var message = conversation.CreateMessage(authorId, text, now, attachment);
            messages.Add(message);
            recipients.Add(new AnnouncementRecipient(memberId, message.Id));
        }

        var announcement = new AudienceAnnouncement(authorId, tourId, text, now, recipients);
        return new AnnouncementDelivery(announcement, newConversations, messages);
    }

    private static Conversation? FindDirect(List<Conversation> conversations, Guid authorId, Guid memberId)
    {
        return conversations.FirstOrDefault(conversation =>
            conversation.Context.IsDirect
            && conversation.CanBeReadBy(authorId)
            && conversation.CanBeReadBy(memberId));
    }
}

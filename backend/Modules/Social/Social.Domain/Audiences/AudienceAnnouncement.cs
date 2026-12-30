using Shared.Domain;
using Shared.Domain.Conversations;

namespace Social.Domain.Audiences;

/// <summary>
/// An announcement of a tour, as it was sent. It never changes, and it knows the messages only by ID, so
/// editing or deleting a message leaves the announcement as it is (P4, P5).
/// </summary>
public sealed class AudienceAnnouncement : AggregateRoot
{
    private readonly List<AnnouncementRecipient> _recipients = [];

    public Guid AuthorId { get; private set; }
    public Guid TourId { get; private set; }
    public MessageContent Text { get; private set; }
    public DateTime SentAt { get; private set; }
    public IReadOnlyList<AnnouncementRecipient> Recipients => _recipients;

    private AudienceAnnouncement()
    {
        Text = null!;
    }

    public AudienceAnnouncement(
        Guid authorId, Guid tourId, string text, DateTime sentAt, List<AnnouncementRecipient> recipients)
        : base(Guid.NewGuid())
    {
        AuthorId = authorId;
        TourId = tourId;
        Text = new MessageContent(text);
        SentAt = sentAt;
        _recipients.AddRange(recipients);
    }
}

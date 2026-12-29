namespace Social.Domain.Audiences;

/// <summary>
/// A member who received an announcement, with the message that brought it.
/// </summary>
public sealed record AnnouncementRecipient
{
    public Guid MemberId { get; private init; }
    public Guid MessageId { get; private init; }

    private AnnouncementRecipient() { }

    public AnnouncementRecipient(Guid memberId, Guid messageId)
    {
        MemberId = memberId;
        MessageId = messageId;
    }
}

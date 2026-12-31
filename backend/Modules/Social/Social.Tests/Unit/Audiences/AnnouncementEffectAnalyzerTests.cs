using FluentAssertions;
using Shared.Domain.Conversations;
using Social.Domain.Audiences;
using Xunit;

namespace Social.Tests.Unit.Audiences;

public class AnnouncementEffectAnalyzerTests
{
    private static readonly DateTime SentAt = new(2026, 12, 30, 10, 0, 0, DateTimeKind.Utc);
    private static readonly DateTime ReadAt = SentAt.AddHours(2);
    private static readonly DateTime BeforeReading = ReadAt.AddHours(-1);
    private static readonly DateTime AfterReading = ReadAt.AddHours(1);

    private readonly Guid _authorId = Guid.NewGuid();
    private readonly AnnouncementEffectAnalyzer _analyzer = new();

    [Fact]
    public void Starting_and_completing_the_tour_are_counted_separately_and_only_after_reading()
    {
        var (bothAfter, bothAfterMessage) = Reader();
        var (completedAfter, completedAfterMessage) = Reader();
        var (bothBefore, bothBeforeMessage) = Reader();
        List<TourActivity> activities =
        [
            new(bothAfter.MemberId, AfterReading, AfterReading.AddMinutes(30)),
            new(completedAfter.MemberId, BeforeReading, AfterReading),
            new(bothBefore.MemberId, BeforeReading, BeforeReading.AddMinutes(30))
        ];

        var effect = _analyzer.Measure(
            Announcement(bothAfter, completedAfter, bothBefore),
            [bothAfterMessage, completedAfterMessage, bothBeforeMessage],
            activities);

        effect.StartedCount.Should().Be(1);
        effect.CompletedCount.Should().Be(2);
    }

    [Fact]
    public void A_member_who_did_not_read_the_announcement_is_counted_neither_as_starting_nor_as_completing()
    {
        var (recipient, message) = Recipient();
        var activity = new TourActivity(recipient.MemberId, AfterReading, AfterReading);

        var effect = _analyzer.Measure(Announcement(recipient), [message], [activity]);

        effect.Should().Be(new AnnouncementEffect(1, 0, 0, 0));
    }

    [Fact]
    public void A_message_that_was_read_and_then_deleted_is_counted_as_read()
    {
        var (recipient, message) = Reader();
        message.Delete(AfterReading);

        var effect = _analyzer.Measure(Announcement(recipient), [message], []);

        effect.ReadCount.Should().Be(1);
    }

    [Fact]
    public void A_message_deleted_before_reading_is_counted_as_received_but_never_as_read()
    {
        var (recipient, message) = Recipient();
        message.Delete(BeforeReading);
        message.MarkAsRead(recipient.MemberId, ReadAt);

        var effect = _analyzer.Measure(Announcement(recipient), [message], []);

        effect.ReceivedCount.Should().Be(1);
        effect.ReadCount.Should().Be(0);
    }

    private AudienceAnnouncement Announcement(params AnnouncementRecipient[] recipients)
    {
        return new AudienceAnnouncement(_authorId, Guid.NewGuid(), "Join me on my new tour.", SentAt, [.. recipients]);
    }

    private (AnnouncementRecipient Recipient, ChatMessage Message) Recipient()
    {
        var memberId = Guid.NewGuid();
        var message = Conversation.CreateDirect(_authorId, memberId)
            .CreateMessage(_authorId, "Join me on my new tour.", SentAt);
        return (new AnnouncementRecipient(memberId, message.Id), message);
    }

    private (AnnouncementRecipient Recipient, ChatMessage Message) Reader()
    {
        var (recipient, message) = Recipient();
        message.MarkAsRead(recipient.MemberId, ReadAt);
        return (recipient, message);
    }
}

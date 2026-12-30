using Shared.Domain.Conversations;

namespace Social.Domain.Audiences;

/// <summary>
/// Measures the effect of an announcement from the messages that brought it and the members' activity on the tour.
/// </summary>
public sealed class AnnouncementEffectAnalyzer
{
    public AnnouncementEffect Measure(
        AudienceAnnouncement announcement, List<ChatMessage> messages, List<TourActivity> tourActivities)
    {
        // A deleted message keeps the time of its first reading, and a message deleted before it was read never
        // gets one, so the time of reading alone tells who read the announcement (P7, P8).
        var readingTimes = messages
            .Where(message => message.ReadAt is not null)
            .ToDictionary(message => message.Id, message => message.ReadAt!.Value);
        var readers = announcement.Recipients
            .Where(recipient => readingTimes.ContainsKey(recipient.MessageId))
            .ToDictionary(recipient => recipient.MemberId, recipient => readingTimes[recipient.MessageId]);
        var readersActivities = tourActivities.Where(activity => readers.ContainsKey(activity.MemberId)).ToList();

        return new AnnouncementEffect(
            announcement.Recipients.Count,
            readers.Count,
            readersActivities.Count(activity => activity.LastStartedAt > readers[activity.MemberId]),
            readersActivities.Count(activity => activity.LastCompletedAt > readers[activity.MemberId]));
    }
}

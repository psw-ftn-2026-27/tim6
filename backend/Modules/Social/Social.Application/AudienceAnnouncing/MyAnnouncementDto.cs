namespace Social.Application.AudienceAnnouncing;

public sealed record MyAnnouncementDto(
    Guid Id,
    Guid TourId,
    string? TourName,
    string Text,
    DateTime SentAt,
    int ReceivedCount,
    int ReadCount,
    int StartedCount,
    int CompletedCount);

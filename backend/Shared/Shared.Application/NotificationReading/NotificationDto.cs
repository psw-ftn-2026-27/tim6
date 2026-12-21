namespace Shared.Application.NotificationReading;

public sealed record NotificationDto(Guid Id, string Type, string Title, string Text,
    Guid? EntityId, DateTime CreatedAt, bool IsRead);

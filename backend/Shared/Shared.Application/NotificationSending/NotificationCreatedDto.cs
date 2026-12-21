namespace Shared.Application.NotificationSending;

public sealed record NotificationCreatedDto(Guid Id, string Type, string Title, string Text, Guid? EntityId);

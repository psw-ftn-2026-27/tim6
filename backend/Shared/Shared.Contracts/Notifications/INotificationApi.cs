namespace Shared.Contracts.Notifications;

public interface INotificationApi
{
    Task SendAsync(SendNotificationDto notification);
}

public sealed record SendNotificationDto(Guid RecipientId, string Type, string Title, string Text, Guid? EntityId);

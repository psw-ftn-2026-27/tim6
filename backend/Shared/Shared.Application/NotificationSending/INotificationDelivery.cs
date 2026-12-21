namespace Shared.Application.NotificationSending;

public interface INotificationDelivery
{
    Task TrySendAsync(Guid recipientId, NotificationCreatedDto notification);
}

using Shared.Domain.Notifications;

namespace Shared.Application.Notifications;

public interface INotificationRepository
{
    Task<Notification?> GetAsync(Guid id);
    Task<List<Notification>> GetUnreadByRecipientAsync(Guid recipientId);
    void Add(Notification notification);
    void Remove(Notification notification);
}

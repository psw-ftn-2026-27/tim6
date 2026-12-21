using Shared.Domain.Notifications;

namespace Shared.Application.Notifications;

public interface INotificationPreferencesRepository
{
    Task<NotificationPreferences?> GetByUserIdAsync(Guid userId);
    void Add(NotificationPreferences preferences);
}

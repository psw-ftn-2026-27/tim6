using Shared.Application.NotificationReading;
using Shared.Domain;

namespace Shared.Application.Notifications;

public interface INotificationReadRepository
{
    Task<PageResult<NotificationDto>> GetPageAsync(Guid recipientId, int page, int pageSize);
    Task<int> GetUnreadCountAsync(Guid recipientId);
}

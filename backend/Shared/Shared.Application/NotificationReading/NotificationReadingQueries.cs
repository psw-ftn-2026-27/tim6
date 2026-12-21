using Shared.Application.Notifications;
using Shared.Domain;

namespace Shared.Application.NotificationReading;

public sealed class NotificationReadingQueries
{
    private readonly INotificationReadRepository _repository;

    public NotificationReadingQueries(INotificationReadRepository repository) => _repository = repository;

    public Task<PageResult<NotificationDto>> GetAsync(Guid userId, int page, int pageSize) =>
        _repository.GetPageAsync(userId, Math.Max(1, page), Math.Clamp(pageSize, 1, 100));

    public Task<int> GetUnreadCountAsync(Guid userId) => _repository.GetUnreadCountAsync(userId);
}

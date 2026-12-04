using Microsoft.EntityFrameworkCore;
using Shared.Application.NotificationReading;
using Shared.Application.Notifications;
using Shared.Domain;

namespace Shared.Infrastructure.Persistence.Notifications;

internal sealed class NotificationReadRepository : INotificationReadRepository
{
    private readonly SharedDbContext _dbContext;

    public NotificationReadRepository(SharedDbContext dbContext) => _dbContext = dbContext;

    public async Task<PageResult<NotificationDto>> GetPageAsync(Guid recipientId, int page, int pageSize)
    {
        var notifications = _dbContext.Notifications.AsNoTracking()
            .Where(notification => notification.RecipientId == recipientId);
        var count = await notifications.CountAsync();
        var items = await notifications.OrderByDescending(notification => notification.CreatedAt)
            .ThenByDescending(notification => notification.Id)
            .Skip((page - 1) * pageSize).Take(pageSize)
            .Select(notification => new NotificationDto(notification.Id, notification.Type,
                notification.Title, notification.Text, notification.EntityId,
                notification.CreatedAt, notification.IsRead)).ToListAsync();
        return new PageResult<NotificationDto>(items, count);
    }

    public Task<int> GetUnreadCountAsync(Guid recipientId) =>
        _dbContext.Notifications.CountAsync(notification => notification.RecipientId == recipientId && !notification.IsRead);
}

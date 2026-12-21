using Microsoft.EntityFrameworkCore;
using Shared.Application.Notifications;
using Shared.Domain.Notifications;

namespace Shared.Infrastructure.Persistence.Notifications;

internal sealed class NotificationRepository : INotificationRepository
{
    private readonly SharedDbContext _dbContext;

    public NotificationRepository(SharedDbContext dbContext) => _dbContext = dbContext;

    public Task<Notification?> GetAsync(Guid id) =>
        _dbContext.Notifications.FirstOrDefaultAsync(notification => notification.Id == id);

    public Task<List<Notification>> GetUnreadByRecipientAsync(Guid recipientId) =>
        _dbContext.Notifications.Where(notification => notification.RecipientId == recipientId && !notification.IsRead).ToListAsync();

    public void Add(Notification notification) => _dbContext.Notifications.Add(notification);

    public void Remove(Notification notification) => _dbContext.Notifications.Remove(notification);
}

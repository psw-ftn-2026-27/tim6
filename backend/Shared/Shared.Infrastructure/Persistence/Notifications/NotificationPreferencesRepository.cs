using Microsoft.EntityFrameworkCore;
using Shared.Application.Notifications;
using Shared.Domain.Notifications;

namespace Shared.Infrastructure.Persistence.Notifications;

internal sealed class NotificationPreferencesRepository : INotificationPreferencesRepository
{
    private readonly SharedDbContext _dbContext;

    public NotificationPreferencesRepository(SharedDbContext dbContext) => _dbContext = dbContext;

    public Task<NotificationPreferences?> GetByUserIdAsync(Guid userId) =>
        _dbContext.NotificationPreferences.FirstOrDefaultAsync(preferences => preferences.UserId == userId);

    public void Add(NotificationPreferences preferences) => _dbContext.NotificationPreferences.Add(preferences);
}

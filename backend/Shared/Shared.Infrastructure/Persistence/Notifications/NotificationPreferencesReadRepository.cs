using Microsoft.EntityFrameworkCore;
using Shared.Application.Notifications;

namespace Shared.Infrastructure.Persistence.Notifications;

internal sealed class NotificationPreferencesReadRepository : INotificationPreferencesReadRepository
{
    private readonly SharedDbContext _dbContext;

    public NotificationPreferencesReadRepository(SharedDbContext dbContext) => _dbContext = dbContext;

    public async Task<IReadOnlyCollection<string>> GetDisabledTypesAsync(Guid userId)
    {
        var disabled = await _dbContext.NotificationPreferences.AsNoTracking()
            .Where(preferences => preferences.UserId == userId)
            .Select(preferences => EF.Property<List<string>>(preferences, "_disabledTypes"))
            .FirstOrDefaultAsync();
        return disabled ?? [];
    }
}

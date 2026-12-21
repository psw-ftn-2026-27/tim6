namespace Shared.Application.Notifications;

public interface INotificationPreferencesReadRepository
{
    Task<IReadOnlyCollection<string>> GetDisabledTypesAsync(Guid userId);
}

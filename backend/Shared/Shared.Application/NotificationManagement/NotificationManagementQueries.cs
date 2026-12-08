using Shared.Application.Notifications;

namespace Shared.Application.NotificationManagement;

public sealed class NotificationManagementQueries
{
    private readonly INotificationPreferencesReadRepository _repository;
    private readonly NotificationTypeCatalog _catalog;

    public NotificationManagementQueries(INotificationPreferencesReadRepository repository,
        NotificationTypeCatalog catalog)
    {
        _repository = repository;
        _catalog = catalog;
    }

    public async Task<IReadOnlyCollection<NotificationPreferenceDto>> GetPreferencesAsync(Guid userId)
    {
        var disabled = await _repository.GetDisabledTypesAsync(userId);
        return _catalog.Types.Select(type =>
            new NotificationPreferenceDto(type.Type, type.Name, type.Description,
                !disabled.Contains(type.Type))).ToArray();
    }
}

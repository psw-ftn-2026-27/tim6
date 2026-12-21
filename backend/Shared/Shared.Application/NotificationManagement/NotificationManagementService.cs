using Shared.Application.Notifications;
using Shared.Domain.Exceptions;
using Shared.Domain.Notifications;

namespace Shared.Application.NotificationManagement;

public sealed class NotificationManagementService
{
    private readonly INotificationRepository _repository;
    private readonly INotificationPreferencesRepository _preferencesRepository;
    private readonly NotificationTypeCatalog _catalog;
    private readonly IUnitOfWork _unitOfWork;

    public NotificationManagementService(INotificationRepository repository,
        INotificationPreferencesRepository preferencesRepository, NotificationTypeCatalog catalog,
        IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _preferencesRepository = preferencesRepository;
        _catalog = catalog;
        _unitOfWork = unitOfWork;
    }

    public async Task MarkAsReadAsync(Guid id, Guid userId)
    {
        var notification = await _repository.GetAsync(id) ?? throw new NotFoundException("Notification is not available.");
        notification.MarkAsRead(userId);
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task MarkAllAsReadAsync(Guid userId)
    {
        var notifications = await _repository.GetUnreadByRecipientAsync(userId);
        foreach (var notification in notifications) notification.MarkAsRead(userId);
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task DeleteAsync(Guid id, Guid userId)
    {
        var notification = await _repository.GetAsync(id) ?? throw new NotFoundException("Notification is not available.");
        notification.EnsureCanDelete(userId);
        _repository.Remove(notification);
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task SetTypeEnabledAsync(Guid userId, string typeValue, bool enabled)
    {
        var type = _catalog.Require(typeValue);
        var preferences = await _preferencesRepository.GetByUserIdAsync(userId);
        if (preferences is null)
        {
            preferences = new NotificationPreferences(userId);
            _preferencesRepository.Add(preferences);
        }

        if (enabled) preferences.Enable(userId, type);
        else preferences.Disable(userId, type);
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task DisableAllAsync(Guid userId)
    {
        var preferences = await _preferencesRepository.GetByUserIdAsync(userId);
        if (preferences is null)
        {
            preferences = new NotificationPreferences(userId);
            _preferencesRepository.Add(preferences);
        }

        preferences.DisableAll(userId, _catalog.Types.Select(type => new NotificationType(type.Type)));
        await _unitOfWork.SaveChangesAsync();
    }
}

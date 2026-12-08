using Shared.Application.Notifications;
using Shared.Contracts.Notifications;
using Shared.Domain.Notifications;

namespace Shared.Application.NotificationSending;

public sealed class NotificationSendingService : INotificationApi
{
    private readonly INotificationRepository _repository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly INotificationDelivery _delivery;
    private readonly INotificationPreferencesRepository _preferences;
    private readonly NotificationTypeCatalog _catalog;

    public NotificationSendingService(INotificationRepository repository, IUnitOfWork unitOfWork,
        INotificationDelivery delivery, INotificationPreferencesRepository preferences,
        NotificationTypeCatalog catalog)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
        _delivery = delivery;
        _preferences = preferences;
        _catalog = catalog;
    }

    public async Task SendAsync(SendNotificationDto dto)
    {
        var type = _catalog.Require(dto.Type);
        var preferences = await _preferences.GetByUserIdAsync(dto.RecipientId);
        if (preferences is not null && preferences.IsDisabled(type)) return;

        var notification = new Notification(dto.RecipientId, dto.Type, dto.Title, dto.Text, dto.EntityId);
        _repository.Add(notification);
        await _unitOfWork.SaveChangesAsync();
        await _delivery.TrySendAsync(notification.RecipientId, new NotificationCreatedDto(notification.Id,
            notification.Type, notification.Title, notification.Text, notification.EntityId));
    }
}

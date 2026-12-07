using Shared.Application.Notifications;
using Shared.Contracts.Notifications;
using Shared.Domain.Notifications;

namespace Shared.Application.NotificationSending;

public sealed class NotificationSendingService : INotificationApi
{
    private readonly INotificationRepository _repository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly INotificationDelivery _delivery;

    public NotificationSendingService(INotificationRepository repository, IUnitOfWork unitOfWork,
        INotificationDelivery delivery)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
        _delivery = delivery;
    }

    public async Task SendAsync(SendNotificationDto dto)
    {
        var notification = new Notification(dto.RecipientId, dto.Type, dto.Title, dto.Text, dto.EntityId);
        _repository.Add(notification);
        await _unitOfWork.SaveChangesAsync();
        await _delivery.TrySendAsync(notification.RecipientId, new NotificationCreatedDto(notification.Id,
            notification.Type, notification.Title, notification.Text, notification.EntityId));
    }
}

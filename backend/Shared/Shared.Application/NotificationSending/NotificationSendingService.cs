using Shared.Application.Notifications;
using Shared.Contracts.Notifications;
using Shared.Domain.Notifications;

namespace Shared.Application.NotificationSending;

public sealed class NotificationSendingService : INotificationApi
{
    private readonly INotificationRepository _repository;
    private readonly IUnitOfWork _unitOfWork;

    public NotificationSendingService(INotificationRepository repository, IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
    }

    public async Task SendAsync(SendNotificationDto dto)
    {
        _repository.Add(new Notification(dto.RecipientId, dto.Type, dto.Title, dto.Text, dto.EntityId));
        await _unitOfWork.SaveChangesAsync();
    }
}

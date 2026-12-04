using Shared.Application.Notifications;
using Shared.Domain.Exceptions;

namespace Shared.Application.NotificationManagement;

public sealed class NotificationManagementService
{
    private readonly INotificationRepository _repository;
    private readonly IUnitOfWork _unitOfWork;

    public NotificationManagementService(INotificationRepository repository, IUnitOfWork unitOfWork)
    {
        _repository = repository;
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
}

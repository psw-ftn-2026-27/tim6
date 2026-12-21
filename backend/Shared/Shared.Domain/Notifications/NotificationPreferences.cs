using Shared.Domain.Exceptions;

namespace Shared.Domain.Notifications;

public sealed class NotificationPreferences : AggregateRoot
{
    private readonly List<string> _disabledTypes = [];

    public Guid UserId { get; private init; }
    public IReadOnlyCollection<NotificationType> DisabledNotificationTypes =>
        _disabledTypes.Select(value => new NotificationType(value)).ToArray();

    private NotificationPreferences() { }

    public NotificationPreferences(Guid userId) : base(Guid.NewGuid())
    {
        UserId = userId;
    }

    public void Toggle(Guid userId, NotificationType type)
    {
        if (IsDisabled(type))
        {
            Enable(userId, type);
            return;
        }

        Disable(userId, type);
    }

    public void Disable(Guid userId, NotificationType type)
    {
        EnsureOwner(userId);
        if (!_disabledTypes.Contains(type.Value)) _disabledTypes.Add(type.Value);
    }

    public void Enable(Guid userId, NotificationType type)
    {
        EnsureOwner(userId);
        _disabledTypes.Remove(type.Value);
    }

    public void DisableAll(Guid userId, IEnumerable<NotificationType> supportedTypes)
    {
        EnsureOwner(userId);
        foreach (var type in supportedTypes) Disable(userId, type);
    }

    public bool IsDisabled(NotificationType type) => _disabledTypes.Contains(type.Value);

    private void EnsureOwner(Guid userId)
    {
        if (UserId != userId) throw new NotFoundException("Notification preferences don't exist.");
    }
}

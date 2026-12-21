using Shared.Domain.Exceptions;

namespace Shared.Domain.Notifications;

public sealed record NotificationType
{
    public string Value { get; }

    public NotificationType(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new DomainException("Notification type is required.");

        Value = value;
    }
}

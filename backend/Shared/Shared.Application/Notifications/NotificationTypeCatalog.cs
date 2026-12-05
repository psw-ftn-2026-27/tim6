using Shared.Contracts.Notifications;
using Shared.Domain.Exceptions;
using Shared.Domain.Notifications;

namespace Shared.Application.Notifications;

public sealed class NotificationTypeCatalog
{
    public IReadOnlyCollection<NotificationTypeDescription> Types { get; }

    public NotificationTypeCatalog(IEnumerable<NotificationTypeDescription> descriptions)
    {
        var types = descriptions.ToArray();
        foreach (var description in types)
        {
            _ = new NotificationType(description.Type);
            if (string.IsNullOrWhiteSpace(description.Name))
                throw new DomainException("Notification type name is required.");
            if (string.IsNullOrWhiteSpace(description.Description))
                throw new DomainException("Notification type description is required.");
        }

        if (types.Select(description => description.Type).Distinct(StringComparer.Ordinal).Count() != types.Length)
            throw new DomainException("Notification types must be unique.");

        Types = Array.AsReadOnly(types);
    }

    public NotificationType Require(string value)
    {
        var type = new NotificationType(value);
        if (Types.All(description => description.Type != type.Value))
            throw new DomainException("Notification type is not registered.");
        return type;
    }
}

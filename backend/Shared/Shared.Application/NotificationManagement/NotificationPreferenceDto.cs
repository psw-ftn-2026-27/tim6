namespace Shared.Application.NotificationManagement;

public sealed record NotificationPreferenceDto(string Type, string Name, string Description, bool Enabled);

public sealed record SetNotificationPreferenceDto(bool Enabled);

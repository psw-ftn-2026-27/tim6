using Shared.Contracts.Notifications;

namespace Games.Tests.Integration;

// Stands in for the notifications of Shared, because the notifications it stores live on the shared
// schema, which the module's tests cannot read. It only remembers what was sent, so a test can check
// that the members of a formed group were notified. The test base class clears it before every test.
public sealed class RecordingNotificationApi : INotificationApi
{
    private readonly List<SendNotificationDto> _sent = [];

    public IReadOnlyList<SendNotificationDto> Sent => _sent;

    public Task SendAsync(SendNotificationDto notification)
    {
        _sent.Add(notification);
        return Task.CompletedTask;
    }

    public void Clear()
    {
        _sent.Clear();
    }
}

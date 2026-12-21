using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Logging;
using Shared.Application.NotificationSending;

namespace Shared.Api;

internal sealed class SignalRNotificationDelivery : INotificationDelivery
{
    private readonly IHubContext<NotificationsHub> _hub;
    private readonly ILogger<SignalRNotificationDelivery> _logger;

    public SignalRNotificationDelivery(IHubContext<NotificationsHub> hub, ILogger<SignalRNotificationDelivery> logger)
    {
        _hub = hub;
        _logger = logger;
    }

    public async Task TrySendAsync(Guid recipientId, NotificationCreatedDto notification)
    {
        try
        {
            await _hub.Clients.User(recipientId.ToString()).SendAsync("NotificationCreated", notification);
        }
        catch (Exception exception)
        {
            _logger.LogWarning(exception, "Could not deliver the notification through SignalR.");
        }
    }
}

using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;
using Shared.Application.NotificationSending;

namespace Shared.Api;

public static class SharedApiExtensions
{
    public static IMvcBuilder AddSharedControllers(this IMvcBuilder mvc)
    {
        mvc.Services.AddScoped<INotificationDelivery, SignalRNotificationDelivery>();
        return mvc.AddApplicationPart(typeof(SharedApiExtensions).Assembly);
    }

    public static IEndpointRouteBuilder MapSharedNotificationsHub(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapHub<NotificationsHub>("/hubs/shared/notifications");
        return endpoints;
    }
}

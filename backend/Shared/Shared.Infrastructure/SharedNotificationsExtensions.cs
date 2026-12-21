using Microsoft.Extensions.DependencyInjection;
using Shared.Application.NotificationManagement;
using Shared.Application.NotificationReading;
using Shared.Application.NotificationSending;
using Shared.Application.Notifications;
using Shared.Contracts.Notifications;
using Shared.Infrastructure.Persistence.Notifications;

namespace Shared.Infrastructure;

internal static class SharedNotificationsExtensions
{
    public static IServiceCollection AddSharedNotifications(this IServiceCollection services)
    {
        services.AddScoped<INotificationRepository, NotificationRepository>();
        services.AddScoped<INotificationReadRepository, NotificationReadRepository>();
        services.AddScoped<INotificationPreferencesRepository, NotificationPreferencesRepository>();
        services.AddScoped<INotificationPreferencesReadRepository, NotificationPreferencesReadRepository>();
        services.AddSingleton<NotificationTypeCatalog>();
        services.AddScoped<NotificationSendingService>();
        services.AddScoped<INotificationApi>(provider => provider.GetRequiredService<NotificationSendingService>());
        services.AddScoped<NotificationReadingQueries>();
        services.AddScoped<NotificationManagementService>();
        services.AddScoped<NotificationManagementQueries>();
        return services;
    }
}

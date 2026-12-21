using Microsoft.Extensions.DependencyInjection;
using Shared.Contracts.Notifications;

namespace Shared.Infrastructure;

public static class NotificationTypeRegistrationExtensions
{
    public static IServiceCollection AddNotificationType(this IServiceCollection services, string type, string name,
        string description)
    {
        services.AddSingleton(new NotificationTypeDescription(type, name, description));
        return services;
    }
}

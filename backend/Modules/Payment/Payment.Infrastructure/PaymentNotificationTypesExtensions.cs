using Microsoft.Extensions.DependencyInjection;
using Shared.Infrastructure;

namespace Payment.Infrastructure;

internal static class PaymentNotificationTypesExtensions
{
    public static IServiceCollection AddPaymentNotificationTypes(this IServiceCollection services)
    {
        services.AddNotificationType(
            "payment.gift-card-received",
            "Gift card received",
            "Get notified when you receive a gift card.");
        return services;
    }
}

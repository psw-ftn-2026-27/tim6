using Games.Application.SpotSuggestionReviewing;
using Microsoft.Extensions.DependencyInjection;
using Shared.Infrastructure;

namespace Games.Infrastructure;

internal static class GamesNotificationTypesExtensions
{
    public static IServiceCollection AddGamesNotificationTypes(this IServiceCollection services)
    {
        services.AddNotificationType(
            SpotSuggestionReviewingService.ApprovedNotificationType,
            "Spot suggestion approved",
            "Get notified when an administrator approves your hidden spot suggestion.");
        services.AddNotificationType(
            SpotSuggestionReviewingService.RejectedNotificationType,
            "Spot suggestion rejected",
            "Get notified when an administrator rejects your hidden spot suggestion.");
        return services;
    }
}

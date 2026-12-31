using Games.Application.GroupHuntWaiting;
using Games.Application.SpotSuggestionReviewing;
using Games.Application.TeamInviting;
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
        services.AddNotificationType(
            GroupFormationRecorder.GroupFormedNotificationType,
            "Group hunt group formed",
            "Get notified when a group forms in the waiting room of a group hunt you are waiting for.");
        services.AddNotificationType(
            TeamInvitingService.InvitedNotificationType,
            "Team invitation",
            "Get notified when a member of your team invites it to a group hunt.");
        services.AddNotificationType(
            TeamDepartureRecorder.DepartedNotificationType,
            "Team set off",
            "Get notified when your team sets off on a group hunt you accepted.");
        return services;
    }
}

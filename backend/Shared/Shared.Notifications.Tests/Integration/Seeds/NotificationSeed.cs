using Shared.Domain.Notifications;
using Shared.Tests;

namespace Shared.Notifications.Tests.Integration.Seeds;

public static class NotificationSeed
{
    public static readonly Guid ClubId = Guid.Parse("10000000-0000-0000-0000-000000000001");
    public static readonly Guid GiftCardId = Guid.Parse("10000000-0000-0000-0000-000000000002");
    public static readonly Notification OldForExplorer;
    public static readonly Notification NewForExplorer;
    public static readonly Notification ReadForExplorer;
    public static readonly Notification ForSecondExplorer;

    static NotificationSeed()
    {
        OldForExplorer = new Notification(WellKnownUsers.Explorer, "social.club-invitation", "Old", "Old message", ClubId);
        NewForExplorer = new Notification(WellKnownUsers.Explorer, "payment.gift-card-received", "New", "New message", GiftCardId);
        ReadForExplorer = new Notification(WellKnownUsers.Explorer, "games.challenge", "Read", "Read message", null);
        ReadForExplorer.MarkAsRead(WellKnownUsers.Explorer);
        ForSecondExplorer = new Notification(WellKnownUsers.SecondExplorer, "social.club-invitation", "Other", "Other message", null);
    }
}

namespace Shared.Notifications.Tests.Integration.Seeds;

public static class SharedSeed
{
    public static readonly List<object> All =
    [
        NotificationSeed.OldForExplorer,
        NotificationSeed.NewForExplorer,
        NotificationSeed.ReadForExplorer,
        NotificationSeed.ForSecondExplorer
    ];
}

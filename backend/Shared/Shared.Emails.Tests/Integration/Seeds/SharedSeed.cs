namespace Shared.Emails.Tests.Integration.Seeds;

public static class SharedSeed
{
    public static readonly List<object> All =
    [
        EmailSeed.TourReadyForDemoExplorer,
        ScheduledJobSeed.DueTourReadyEmail
    ];
}

using Shared.Application.EmailSending;
using Shared.Domain.Jobs;

namespace Shared.Emails.Tests.Integration.Seeds;

public static class ScheduledJobSeed
{
    public static readonly ScheduledJob DueTourReadyEmail;

    static ScheduledJobSeed()
    {
        DueTourReadyEmail = new ScheduledJob(SendEmailHandler.Name, EmailSeed.TourReadyForDemoExplorer.Id,
            new DateTime(2026, 1, 1, 8, 0, 0, DateTimeKind.Utc));
    }
}

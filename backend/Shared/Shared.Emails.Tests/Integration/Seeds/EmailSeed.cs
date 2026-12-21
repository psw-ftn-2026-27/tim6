using Shared.Domain.Emails;

namespace Shared.Emails.Tests.Integration.Seeds;

public static class EmailSeed
{
    // A demo explorer that Identity seeds in the Development environment, so the recipient has an address.
    public static readonly Guid DemoExplorerId = Guid.Parse("20000000-0000-0000-0000-000000000001");
    public const string DemoExplorerAddress = "explorer1@explorer.dev";

    // Unique for every test run, so a test finds its own email in the shared Mailpit inbox.
    public static readonly string RunReference = Guid.NewGuid().ToString("N");

    public static readonly Email TourReadyForDemoExplorer;

    static EmailSeed()
    {
        TourReadyForDemoExplorer = new Email(DemoExplorerId,
            new EmailTemplate("Tour {{tourName}} is ready, reference {{reference}}",
                "Hello, your tour {{tourName}} is ready: {{link}}"),
            new Dictionary<string, string> { ["tourName"] = "Danube walk", ["reference"] = RunReference },
            "/tours/42");
    }
}

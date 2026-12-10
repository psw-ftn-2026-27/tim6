using System.Net.Http.Json;
using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;
using Shared.Application.EmailSending;
using Shared.Application.JobRunning;
using Shared.Contracts.Email;
using Shared.Domain.Jobs;
using Shared.Emails.Tests.Integration.Seeds;
using Shared.Infrastructure.Persistence;
using Shared.Tests;
using Xunit;

namespace Shared.Emails.Tests.Integration.EmailSending;

public class EmailSendingCommandTests : BaseIntegrationTest
{
    // Mailpit's HTTP API, next to its SMTP port 1025 from appsettings.Development.json.
    private const string MailpitApiUrl = "http://localhost:8025/";

    public EmailSendingCommandTests(SharedEmailsApiFactory factory) : base(factory) { }

    [Fact]
    public async Task A_sent_email_is_stored_and_a_job_is_scheduled_for_it_for_now()
    {
        using var scope = Factory.Services.CreateScope();
        var api = scope.ServiceProvider.GetRequiredService<IEmailApi>();
        await using var arrangeContext = Factory.CreateContext<SharedDbContext>();
        var countBefore = arrangeContext.Emails.Count();
        var sentAt = DateTime.UtcNow;

        await api.SendAsync(new SendEmailDto(
            RecipientId: WellKnownUsers.Explorer,
            Template: new EmailTemplateDto("Tour {{tourName}} is ready", "Hello, your tour is ready: {{link}}"),
            Data: new Dictionary<string, string> { ["tourName"] = "Danube walk" },
            LinkPath: "/tours/42"));

        await using var assertContext = Factory.CreateContext<SharedDbContext>();
        assertContext.Emails.Count().Should().Be(countBefore + 1);
        var stored = assertContext.Emails.Single(email => email.RecipientId == WellKnownUsers.Explorer);
        stored.Template.Subject.Should().Be("Tour {{tourName}} is ready");
        stored.LinkPath.Should().Be("/tours/42");
        var job = assertContext.ScheduledJobs.Single(job => job.EntityId == stored.Id);
        job.JobName.Should().Be(SendEmailHandler.Name);
        job.Status.Should().Be(ScheduledJobStatus.Scheduled);
        job.ScheduledFor.Should().BeCloseTo(sentAt, TimeSpan.FromSeconds(5));
    }

    [Fact]
    public async Task A_run_job_hands_the_mail_server_an_email_to_the_recipient_address_with_filled_subject_body_and_full_link()
    {
        using var scope = Factory.Services.CreateScope();
        var service = scope.ServiceProvider.GetRequiredService<JobRunningService>();

        await service.RunAsync(ScheduledJobSeed.DueTourReadyEmail.Id);

        await using var assertContext = Factory.CreateContext<SharedDbContext>();
        assertContext.ScheduledJobs.Single(job => job.Id == ScheduledJobSeed.DueTourReadyEmail.Id)
            .Attempts.Should().ContainSingle().Which.Error.Should().BeNull();
        var delivered = await ReadDeliveredEmailAsync(EmailSeed.RunReference);
        delivered.To.Select(recipient => recipient.Address).Should().Equal(EmailSeed.DemoExplorerAddress);
        delivered.Subject.Should().Be($"Tour Danube walk is ready, reference {EmailSeed.RunReference}");
        delivered.Text.Trim().Should().Be("Hello, your tour Danube walk is ready: http://localhost:4200/tours/42");
    }

    private static async Task<MailpitMessage> ReadDeliveredEmailAsync(string reference)
    {
        using var mailpit = new HttpClient { BaseAddress = new Uri(MailpitApiUrl) };
        var found = await mailpit.GetFromJsonAsync<MailpitSearch>(
            $"api/v1/search?query={Uri.EscapeDataString(reference)}", JsonOptions);
        var summary = found!.Messages.Should().ContainSingle().Subject;
        return (await mailpit.GetFromJsonAsync<MailpitMessage>($"api/v1/message/{summary.Id}", JsonOptions))!;
    }

    private sealed record MailpitSearch(List<MailpitSummary> Messages);

    private sealed record MailpitSummary(string Id);

    private sealed record MailpitMessage(List<MailpitAddress> To, string Subject, string Text);

    private sealed record MailpitAddress(string Address);
}

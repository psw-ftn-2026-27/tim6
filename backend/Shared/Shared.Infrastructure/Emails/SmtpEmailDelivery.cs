using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Configuration;
using MimeKit;
using MimeKit.Text;
using Shared.Application.EmailSending;

namespace Shared.Infrastructure.Emails;

internal sealed class SmtpEmailDelivery : IEmailDelivery
{
    private readonly IConfiguration _configuration;

    public SmtpEmailDelivery(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    // The settings are read when an email is sent, not when the class is created: every job
    // handler is created for every job, and a job that sends no email must not fail on them.
    public async Task SendAsync(string recipientAddress, string subject, string body)
    {
        var host = RequireSetting("Email:SmtpHost");
        var port = int.Parse(RequireSetting("Email:SmtpPort"));
        var senderAddress = RequireSetting("Email:SenderAddress");

        var message = new MimeMessage();
        message.From.Add(MailboxAddress.Parse(senderAddress));
        message.To.Add(MailboxAddress.Parse(recipientAddress));
        message.Subject = subject;
        message.Body = new TextPart(TextFormat.Plain) { Text = body };

        using var client = new SmtpClient();
        await client.ConnectAsync(host, port, SecureSocketOptions.Auto);
        await client.SendAsync(message);
        await client.DisconnectAsync(true);
    }

    private string RequireSetting(string key)
    {
        var value = _configuration[key];
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new InvalidOperationException($"The setting {key} is not configured.");
        }

        return value;
    }
}

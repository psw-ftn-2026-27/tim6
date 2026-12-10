namespace Shared.Application.EmailSending;

public interface IEmailDelivery
{
    Task SendAsync(string recipientAddress, string subject, string body);
}

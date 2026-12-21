using Shared.Application.Emails;
using Shared.Contracts.Jobs;
using Shared.Domain.Exceptions;

namespace Shared.Application.EmailSending;

public sealed class SendEmailHandler : IJobHandler
{
    public const string Name = "shared.send-email";

    private readonly IEmailRepository _emails;
    private readonly IRecipientAddressLookup _addresses;
    private readonly IEmailDelivery _delivery;
    private readonly EmailSettings _settings;

    public SendEmailHandler(IEmailRepository emails, IRecipientAddressLookup addresses, IEmailDelivery delivery,
        EmailSettings settings)
    {
        _emails = emails;
        _addresses = addresses;
        _delivery = delivery;
        _settings = settings;
    }

    public string JobName => Name;

    public async Task HandleAsync(Guid? entityId, DateTime scheduledFor)
    {
        var email = await _emails.GetAsync(entityId!.Value)
            ?? throw new NotFoundException("Email doesn't exist.");
        var address = await _addresses.FindAddressAsync(email.RecipientId)
            ?? throw new NotFoundException("The recipient of the email has no address.");

        var message = email.Compose(_settings.ClientBaseUrl);
        await _delivery.SendAsync(address, message.Subject, message.Body);
    }
}

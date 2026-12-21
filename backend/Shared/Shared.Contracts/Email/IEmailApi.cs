namespace Shared.Contracts.Email;

public interface IEmailApi
{
    Task SendAsync(SendEmailDto email);
}

public sealed record EmailTemplateDto(string Subject, string Body);

public sealed record SendEmailDto(Guid RecipientId, EmailTemplateDto Template,
    IReadOnlyDictionary<string, string> Data, string? LinkPath);

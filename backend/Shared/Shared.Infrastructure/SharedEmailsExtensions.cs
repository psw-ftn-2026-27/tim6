using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Shared.Application.EmailSending;
using Shared.Application.Emails;
using Shared.Contracts.Email;
using Shared.Infrastructure.Emails;
using Shared.Infrastructure.Persistence.Emails;

namespace Shared.Infrastructure;

internal static class SharedEmailsExtensions
{
    public static IServiceCollection AddSharedEmails(this IServiceCollection services)
    {
        services.AddScoped<IEmailRepository, EmailRepository>();
        services.AddScoped<IEmailDelivery, SmtpEmailDelivery>();
        services.AddSingleton(provider => new EmailSettings(
            provider.GetRequiredService<IConfiguration>()["Email:ClientBaseUrl"] ?? string.Empty));

        services.AddScoped<EmailSendingService>();
        services.AddScoped<IEmailApi>(provider => provider.GetRequiredService<EmailSendingService>());
        services.AddJobHandler<SendEmailHandler>();

        return services;
    }
}

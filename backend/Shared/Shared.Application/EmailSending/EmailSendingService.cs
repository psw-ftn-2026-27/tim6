using Shared.Application.Emails;
using Shared.Application.Jobs;
using Shared.Contracts.Email;
using Shared.Domain.Emails;
using Shared.Domain.Jobs;

namespace Shared.Application.EmailSending;

public sealed class EmailSendingService : IEmailApi
{
    private readonly IEmailRepository _emails;
    private readonly IScheduledJobRepository _jobs;
    private readonly IUnitOfWork _unitOfWork;

    public EmailSendingService(IEmailRepository emails, IScheduledJobRepository jobs, IUnitOfWork unitOfWork)
    {
        _emails = emails;
        _jobs = jobs;
        _unitOfWork = unitOfWork;
    }

    public async Task SendAsync(SendEmailDto dto)
    {
        var template = new EmailTemplate(dto.Template.Subject, dto.Template.Body);
        var email = new Email(dto.RecipientId, template, dto.Data, dto.LinkPath);
        _emails.Add(email);
        _jobs.Add(new ScheduledJob(SendEmailHandler.Name, email.Id, DateTime.UtcNow));

        await _unitOfWork.SaveChangesAsync();
    }
}

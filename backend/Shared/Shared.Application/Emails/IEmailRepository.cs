using Shared.Domain.Emails;

namespace Shared.Application.Emails;

public interface IEmailRepository
{
    Task<Email?> GetAsync(Guid id);
    void Add(Email email);
}

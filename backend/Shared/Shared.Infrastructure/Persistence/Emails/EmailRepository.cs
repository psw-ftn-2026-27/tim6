using Microsoft.EntityFrameworkCore;
using Shared.Application.Emails;
using Shared.Domain.Emails;

namespace Shared.Infrastructure.Persistence.Emails;

internal sealed class EmailRepository : IEmailRepository
{
    private readonly SharedDbContext _dbContext;

    public EmailRepository(SharedDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<Email?> GetAsync(Guid id)
    {
        return _dbContext.Emails.FirstOrDefaultAsync(email => email.Id == id);
    }

    public void Add(Email email)
    {
        _dbContext.Emails.Add(email);
    }
}

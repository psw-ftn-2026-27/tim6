using Games.Application.CoinAccounts;
using Games.Domain.CoinAccounts;
using Microsoft.EntityFrameworkCore;

namespace Games.Infrastructure.Persistence.CoinAccounts;

internal sealed class CoinAccountRepository : ICoinAccountRepository
{
    private readonly GamesDbContext _dbContext;

    public CoinAccountRepository(GamesDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<CoinAccount?> GetByTouristAsync(Guid touristId)
    {
        return _dbContext.CoinAccounts.FirstOrDefaultAsync(account => account.TouristId == touristId);
    }

    public void Add(CoinAccount account)
    {
        _dbContext.CoinAccounts.Add(account);
    }
}

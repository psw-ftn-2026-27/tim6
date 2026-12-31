using Games.Application.CoinAccounts;
using Games.Application.Coins;
using Microsoft.EntityFrameworkCore;
using Shared.Domain;

namespace Games.Infrastructure.Persistence.CoinAccounts;

internal sealed class CoinAccountReadRepository : ICoinAccountReadRepository
{
    private readonly GamesDbContext _dbContext;

    public CoinAccountReadRepository(GamesDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    // PostgreSQL puts missing times first in a descending order, so the starting balance is moved to
    // the end explicitly. The ID keeps the pages stable when two changes have the same time.
    public async Task<PageResult<CoinChangeDto>?> GetHistoryAsync(Guid touristId, int page, int pageSize)
    {
        var accounts = _dbContext.CoinAccounts.Where(account => account.TouristId == touristId);
        if (!await accounts.AnyAsync())
        {
            return null;
        }

        var changes = accounts.SelectMany(account => account.Changes);

        var totalCount = await changes.CountAsync();
        var items = await changes
            .OrderBy(change => change.OccurredAt == null)
            .ThenByDescending(change => change.OccurredAt)
            .ThenBy(change => change.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(change => new CoinChangeDto(change.Amount, change.Reason.Kind, change.Reason.Name, change.OccurredAt))
            .ToListAsync();

        return new PageResult<CoinChangeDto>(items, totalCount);
    }
}

using Games.Application.SpotBankEntries;
using Games.Domain.SpotBankEntries;

namespace Games.Infrastructure.Persistence.SpotBankEntries;

internal sealed class SpotBankEntryRepository : ISpotBankEntryRepository
{
    private readonly GamesDbContext _dbContext;

    public SpotBankEntryRepository(GamesDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public void Add(SpotBankEntry entry)
    {
        _dbContext.SpotBankEntries.Add(entry);
    }
}

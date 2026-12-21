using Games.Application.ExplorerExperiences;
using Microsoft.EntityFrameworkCore;

namespace Games.Infrastructure.Persistence.ExplorerExperiences;

internal sealed class ExplorerExperienceReadRepository : IExplorerExperienceReadRepository
{
    private readonly GamesDbContext _dbContext;

    public ExplorerExperienceReadRepository(GamesDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<int?> GetTotalXpAsync(Guid touristId)
    {
        return _dbContext.ExplorerExperiences
            .Where(experience => experience.TouristId == touristId)
            .Select(experience => (int?)experience.TotalXp)
            .FirstOrDefaultAsync();
    }
}

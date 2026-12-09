using Games.Application.ExplorerExperiences;
using Games.Domain.ExplorerExperiences;
using Microsoft.EntityFrameworkCore;

namespace Games.Infrastructure.Persistence.ExplorerExperiences;

internal sealed class ExplorerExperienceRepository : IExplorerExperienceRepository
{
    private readonly GamesDbContext _dbContext;

    public ExplorerExperienceRepository(GamesDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<ExplorerExperience?> GetByTouristAsync(Guid touristId)
    {
        return _dbContext.ExplorerExperiences.FirstOrDefaultAsync(experience => experience.TouristId == touristId);
    }

    public void Add(ExplorerExperience experience)
    {
        _dbContext.ExplorerExperiences.Add(experience);
    }
}

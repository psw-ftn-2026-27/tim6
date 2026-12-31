using Games.Application.Stories;
using Games.Application.StoryAuthoring;
using Microsoft.EntityFrameworkCore;

namespace Games.Infrastructure.Persistence.Stories;

internal sealed class StoryReadRepository : IStoryReadRepository
{
    private readonly GamesDbContext _dbContext;

    public StoryReadRepository(GamesDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<List<StorySummaryDto>> GetAllAsync()
    {
        return _dbContext.Stories
            .AsNoTracking()
            .OrderByDescending(story => story.CreatedAt)
            .ThenBy(story => story.Id)
            .Select(story => new StorySummaryDto(story.Id, story.Name, story.Status, story.Episodes.Count))
            .ToListAsync();
    }
}

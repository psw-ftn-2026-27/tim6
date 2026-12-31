using Games.Application.StoryPlays;
using Games.Domain.StoryPlays;
using Microsoft.EntityFrameworkCore;

namespace Games.Infrastructure.Persistence.StoryPlays;

internal sealed class StoryPlayRepository : IStoryPlayRepository
{
    private readonly GamesDbContext _dbContext;

    public StoryPlayRepository(GamesDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<StoryPlay?> GetAsync(Guid storyId, Guid explorerId)
    {
        return _dbContext.StoryPlays.FirstOrDefaultAsync(play => play.StoryId == storyId && play.ExplorerId == explorerId);
    }

    public Task<List<StoryPlay>> GetAllForStoryAsync(Guid storyId)
    {
        return _dbContext.StoryPlays
            .Where(play => play.StoryId == storyId)
            .ToListAsync();
    }

    public Task<bool> ExistsForStoryAsync(Guid storyId)
    {
        return _dbContext.StoryPlays.AnyAsync(play => play.StoryId == storyId);
    }

    public void Add(StoryPlay play)
    {
        _dbContext.StoryPlays.Add(play);
    }
}

using Games.Application.Stories;
using Games.Domain.Stories;
using Microsoft.EntityFrameworkCore;

namespace Games.Infrastructure.Persistence.Stories;

internal sealed class StoryRepository : IStoryRepository
{
    private readonly GamesDbContext _dbContext;

    public StoryRepository(GamesDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<Story?> GetByIdAsync(Guid id)
    {
        return _dbContext.Stories.FirstOrDefaultAsync(story => story.Id == id);
    }

    public void Add(Story story)
    {
        _dbContext.Stories.Add(story);
    }

    public void Remove(Story story)
    {
        _dbContext.Stories.Remove(story);
    }
}

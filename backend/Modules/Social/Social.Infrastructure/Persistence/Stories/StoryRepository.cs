using Microsoft.EntityFrameworkCore;
using Social.Application.Stories;
using Social.Domain.Stories;

namespace Social.Infrastructure.Persistence.Stories;

internal sealed class StoryRepository : IStoryRepository
{
    private readonly SocialDbContext _dbContext;

    public StoryRepository(SocialDbContext dbContext)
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

using Microsoft.EntityFrameworkCore;
using Social.Application.Stories;
using Social.Application.StoryAuthoring;

namespace Social.Infrastructure.Persistence.Stories;

internal sealed class StoryReadRepository : IStoryReadRepository
{
    private readonly SocialDbContext _dbContext;

    public StoryReadRepository(SocialDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<List<MyStoryDto>> GetByAuthorAsync(Guid authorId, DateTime activeSince)
    {
        return _dbContext.Stories
            .Where(story => story.AuthorId == authorId)
            .OrderByDescending(story => story.PublishedAt)
            .Select(story => new MyStoryDto(
                story.Id,
                story.Image,
                story.Reference.Type,
                story.Reference.ReferenceId,
                story.Reference.Name,
                story.PublishedAt,
                story.PublishedAt > activeSince,
                story.IsHighlight))
            .ToListAsync();
    }
}

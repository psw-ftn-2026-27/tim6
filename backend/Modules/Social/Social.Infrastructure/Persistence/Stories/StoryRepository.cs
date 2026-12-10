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

    public Task<List<Story>> GetHighlightsOfTourAsync(Guid authorId, Guid tourId)
    {
        return HighlightsOfTour(authorId, tourId).ToListAsync();
    }

    public Task<List<Story>> GetOtherHighlightsOfTourAsync(Guid authorId, Guid tourId, Guid exceptStoryId)
    {
        return HighlightsOfTour(authorId, tourId)
            .Where(story => story.Id != exceptStoryId)
            .ToListAsync();
    }

    public void Add(Story story)
    {
        _dbContext.Stories.Add(story);
    }

    public void Remove(Story story)
    {
        _dbContext.Stories.Remove(story);
    }

    private IQueryable<Story> HighlightsOfTour(Guid authorId, Guid tourId)
    {
        return _dbContext.Stories.Where(story => story.AuthorId == authorId
            && story.IsHighlight
            && story.Reference.Type == StoryReferenceType.Tour
            && story.Reference.ReferenceId == tourId);
    }
}

using Social.Domain.Stories;

namespace Social.Application.Stories;

public interface IStoryRepository
{
    Task<Story?> GetByIdAsync(Guid id);
    Task<List<Story>> GetHighlightsOfTourAsync(Guid authorId, Guid tourId);
    Task<List<Story>> GetOtherHighlightsOfTourAsync(Guid authorId, Guid tourId, Guid exceptStoryId);
    void Add(Story story);
    void Remove(Story story);
}

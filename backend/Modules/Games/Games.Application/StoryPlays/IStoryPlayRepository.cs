using Games.Domain.StoryPlays;

namespace Games.Application.StoryPlays;

public interface IStoryPlayRepository
{
    Task<StoryPlay?> GetAsync(Guid storyId, Guid explorerId);
    Task<bool> ExistsForStoryAsync(Guid storyId);
    void Add(StoryPlay play);
}

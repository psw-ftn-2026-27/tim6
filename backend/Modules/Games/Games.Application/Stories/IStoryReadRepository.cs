using Games.Application.StoryAuthoring;

namespace Games.Application.Stories;

public interface IStoryReadRepository
{
    Task<List<StorySummaryDto>> GetAllAsync();
}

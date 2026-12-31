using Games.Application.StoryAuthoring;
using Games.Application.StoryPlaying;

namespace Games.Application.Stories;

public interface IStoryReadRepository
{
    Task<List<StorySummaryDto>> GetAllAsync();

    // Every published story and every story the explorer started, whatever its status is now (P11).
    Task<List<AvailableStoryDto>> GetAvailableAsync(Guid explorerId);
}

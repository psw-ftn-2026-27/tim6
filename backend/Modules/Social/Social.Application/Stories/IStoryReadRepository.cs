using Social.Application.StoryAuthoring;

namespace Social.Application.Stories;

public interface IStoryReadRepository
{
    Task<List<MyStoryDto>> GetByAuthorAsync(Guid authorId, DateTime activeSince);
}

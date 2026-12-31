using Games.Domain.Stories;

namespace Games.Application.Stories;

public interface IStoryRepository
{
    Task<Story?> GetByIdAsync(Guid id);
    void Add(Story story);
    void Remove(Story story);
}

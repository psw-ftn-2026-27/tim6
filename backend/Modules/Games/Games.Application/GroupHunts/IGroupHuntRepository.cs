using Games.Domain.GroupHunts;

namespace Games.Application.GroupHunts;

public interface IGroupHuntRepository
{
    Task<GroupHunt?> GetByIdAsync(Guid id);
    void Add(GroupHunt hunt);
    void Remove(GroupHunt hunt);
}

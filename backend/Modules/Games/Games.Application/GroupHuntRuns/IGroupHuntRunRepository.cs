using Games.Domain.GroupHuntRuns;

namespace Games.Application.GroupHuntRuns;

public interface IGroupHuntRunRepository
{
    Task<GroupHuntRun?> GetByIdAsync(Guid id);
    void Add(GroupHuntRun run);
}

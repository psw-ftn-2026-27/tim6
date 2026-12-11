using Games.Domain.GroupHuntRuns;

namespace Games.Application.GroupHuntRuns;

public interface IGroupHuntRunRepository
{
    void Add(GroupHuntRun run);
}

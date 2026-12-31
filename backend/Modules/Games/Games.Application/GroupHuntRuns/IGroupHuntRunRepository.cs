using Games.Domain.GroupHuntRuns;

namespace Games.Application.GroupHuntRuns;

public interface IGroupHuntRunRepository
{
    Task<GroupHuntRun?> GetByIdAsync(Guid id);
    // Every run in progress that has at least one of the tourists as a member.
    Task<List<GroupHuntRun>> GetInProgressWithAnyMemberAsync(List<Guid> touristIds);
    void Add(GroupHuntRun run);
}

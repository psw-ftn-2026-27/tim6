using Games.Domain.Teams;

namespace Games.Application.Teams;

public interface ITeamRepository
{
    Task<Team?> GetByIdAsync(Guid id);
    // Every team that has at least one of the tourists as a member.
    Task<List<Team>> GetWithAnyMemberAsync(List<Guid> touristIds);
    void Add(Team team);
    void Remove(Team team);
}

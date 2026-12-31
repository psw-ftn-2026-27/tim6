using Games.Application.Teams;
using Games.Domain.Teams;
using Microsoft.EntityFrameworkCore;

namespace Games.Infrastructure.Persistence.Teams;

internal sealed class TeamRepository : ITeamRepository
{
    private readonly GamesDbContext _dbContext;

    public TeamRepository(GamesDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<Team?> GetByIdAsync(Guid id)
    {
        return _dbContext.Teams.FirstOrDefaultAsync(team => team.Id == id);
    }

    public Task<List<Team>> GetWithAnyMemberAsync(List<Guid> touristIds)
    {
        return _dbContext.Teams
            .Where(team => team.Members.Any(member => touristIds.Contains(member.TouristId)))
            .ToListAsync();
    }

    public void Add(Team team)
    {
        _dbContext.Teams.Add(team);
    }

    public void Remove(Team team)
    {
        _dbContext.Teams.Remove(team);
    }
}

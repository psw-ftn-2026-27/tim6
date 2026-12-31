using Games.Application.TeamManaging;
using Games.Application.Teams;
using Microsoft.EntityFrameworkCore;

namespace Games.Infrastructure.Persistence.Teams;

internal sealed class TeamReadRepository : ITeamReadRepository
{
    private readonly GamesDbContext _dbContext;

    public TeamReadRepository(GamesDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<List<TeamSummaryDto>> GetWithMemberAsync(Guid touristId)
    {
        return _dbContext.Teams
            .AsNoTracking()
            .Where(team => team.Members.Any(member => member.TouristId == touristId))
            .OrderByDescending(team => team.FormedAt)
            .Select(team => new TeamSummaryDto(team.Id, team.Name.Value, team.Members.Count, team.FormedAt))
            .ToListAsync();
    }

    public Task<TeamWithMemberIdsDto?> GetForMemberAsync(Guid teamId, Guid touristId)
    {
        return _dbContext.Teams
            .AsNoTracking()
            .Where(team => team.Id == teamId && team.Members.Any(member => member.TouristId == touristId))
            .Select(team => new TeamWithMemberIdsDto(
                team.Id,
                team.Name.Value,
                team.FormedAt,
                team.Members.OrderBy(member => member.JoinedAt).Select(member => member.TouristId).ToList()))
            .FirstOrDefaultAsync();
    }

    public Task<int> CountWithMemberAsync(Guid touristId)
    {
        return _dbContext.Teams.CountAsync(team => team.Members.Any(member => member.TouristId == touristId));
    }

    public Task<string?> GetNameAsync(Guid teamId)
    {
        return _dbContext.Teams
            .AsNoTracking()
            .Where(team => team.Id == teamId)
            .Select(team => team.Name.Value)
            .FirstOrDefaultAsync();
    }
}

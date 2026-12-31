using Games.Application.Teams;
using Games.Domain.Teams;
using Shared.Domain.Exceptions;

namespace Games.Application.TeamManaging;

public sealed class TeamManagingService
{
    private readonly ITeamRepository _teamRepository;
    private readonly IUnitOfWork _unitOfWork;

    public TeamManagingService(ITeamRepository teamRepository, IUnitOfWork unitOfWork)
    {
        _teamRepository = teamRepository;
        _unitOfWork = unitOfWork;
    }

    // P5
    public async Task RenameAsync(Guid teamId, Guid touristId, RenameTeamDto rename)
    {
        var team = await LoadAsync(teamId);
        team.Rename(touristId, new TeamName(rename.Name));
        await _unitOfWork.SaveChangesAsync();
    }

    // P6: a team left with fewer than two members stops existing.
    public async Task LeaveAsync(Guid teamId, Guid touristId)
    {
        var team = await LoadAsync(teamId);
        if (team.Leave(touristId))
        {
            _teamRepository.Remove(team);
        }
        await _unitOfWork.SaveChangesAsync();
    }

    private async Task<Team> LoadAsync(Guid teamId)
    {
        return await _teamRepository.GetByIdAsync(teamId)
            ?? throw new NotFoundException($"Team {teamId} does not exist.");
    }
}

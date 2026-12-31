using Games.Application.TeamInvitations;
using Games.Application.TeamInviting;
using Games.Application.Teams;
using Games.Domain.TeamInvitations;
using Games.Domain.Teams;
using Shared.Contracts.Jobs;
using Shared.Domain.Exceptions;

namespace Games.Application.TeamManaging;

public sealed class TeamManagingService
{
    private readonly ITeamRepository _teamRepository;
    private readonly ITeamInvitationRepository _invitationRepository;
    private readonly IJobScheduler _jobs;
    private readonly IUnitOfWork _unitOfWork;

    public TeamManagingService(
        ITeamRepository teamRepository,
        ITeamInvitationRepository invitationRepository,
        IJobScheduler jobs,
        IUnitOfWork unitOfWork)
    {
        _teamRepository = teamRepository;
        _invitationRepository = invitationRepository;
        _jobs = jobs;
        _unitOfWork = unitOfWork;
    }

    // P5
    public async Task RenameAsync(Guid teamId, Guid touristId, RenameTeamDto rename)
    {
        var team = await LoadAsync(teamId);
        team.Rename(touristId, new TeamName(rename.Name));
        await _unitOfWork.SaveChangesAsync();
    }

    // P6: a team left with fewer than two members stops existing, and so does its active invitation;
    // otherwise the member who left can't go on it (team invitation P2). The team and the invitation are
    // saved together, and the deadline of an ended invitation is cancelled after that.
    public async Task LeaveAsync(Guid teamId, Guid touristId)
    {
        var team = await LoadAsync(teamId);
        var invitation = await _invitationRepository.GetActiveOfTeamAsync(teamId);
        var now = DateTime.UtcNow;

        if (team.Leave(touristId))
        {
            _teamRepository.Remove(team);
            invitation?.Cancel();
        }
        else
        {
            invitation?.Withdraw(touristId, now);
        }
        await _unitOfWork.SaveChangesAsync();

        if (invitation is { Status: TeamInvitationStatus.EndedWithoutDeparture })
        {
            await _jobs.CancelAsync(TeamInvitationJobs.Deadline, invitation.Id);
        }
    }

    private async Task<Team> LoadAsync(Guid teamId)
    {
        return await _teamRepository.GetByIdAsync(teamId)
            ?? throw new NotFoundException($"Team {teamId} does not exist.");
    }
}
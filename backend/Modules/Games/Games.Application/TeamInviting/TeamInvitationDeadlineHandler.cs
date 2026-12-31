using Games.Application.TeamInvitations;
using Shared.Contracts.Jobs;

namespace Games.Application.TeamInviting;

// Runs when the fifteen minutes of an invitation run out and checks the departure as an answer does. An
// invitation that already set off or ended does not change, so a late run is harmless.
public sealed class TeamInvitationDeadlineHandler : IJobHandler
{
    private readonly ITeamInvitationRepository _invitationRepository;
    private readonly TeamDepartureRecorder _departureRecorder;
    private readonly IUnitOfWork _unitOfWork;

    public TeamInvitationDeadlineHandler(
        ITeamInvitationRepository invitationRepository,
        TeamDepartureRecorder departureRecorder,
        IUnitOfWork unitOfWork)
    {
        _invitationRepository = invitationRepository;
        _departureRecorder = departureRecorder;
        _unitOfWork = unitOfWork;
    }

    public string JobName => TeamInvitationJobs.Deadline;

    public async Task HandleAsync(Guid? entityId, DateTime scheduledFor)
    {
        var invitation = await _invitationRepository.GetByIdAsync(entityId!.Value);
        if (invitation is null)
        {
            return;
        }

        var outcome = await _departureRecorder.CheckDepartureAsync(invitation, DateTime.UtcNow);
        await _unitOfWork.SaveChangesAsync();

        await _departureRecorder.NotifyDepartedAsync(invitation, outcome);
    }
}

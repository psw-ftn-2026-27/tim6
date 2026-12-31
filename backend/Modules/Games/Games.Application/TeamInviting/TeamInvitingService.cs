using Games.Application.ChallengeProgresses;
using Games.Application.GroupHunts;
using Games.Application.TeamInvitations;
using Games.Application.Teams;
using Games.Domain.TeamInvitations;
using Shared.Contracts.Jobs;
using Shared.Contracts.Notifications;
using Shared.Domain.Exceptions;

namespace Games.Application.TeamInviting;

public sealed class TeamInvitingService
{
    // Registered by the module's infrastructure under the same name.
    public const string InvitedNotificationType = "games.team-invitation";

    private readonly ITeamRepository _teamRepository;
    private readonly IGroupHuntRepository _huntRepository;
    private readonly ITeamInvitationRepository _invitationRepository;
    private readonly IChallengeProgressRepository _progressRepository;
    private readonly PlayerCommitmentsLoader _commitmentsLoader;
    private readonly TeamInviter _inviter;
    private readonly TeamDepartureRecorder _departureRecorder;
    private readonly IJobScheduler _jobs;
    private readonly INotificationApi _notificationApi;
    private readonly IUnitOfWork _unitOfWork;

    public TeamInvitingService(
        ITeamRepository teamRepository,
        IGroupHuntRepository huntRepository,
        ITeamInvitationRepository invitationRepository,
        IChallengeProgressRepository progressRepository,
        PlayerCommitmentsLoader commitmentsLoader,
        TeamInviter inviter,
        TeamDepartureRecorder departureRecorder,
        IJobScheduler jobs,
        INotificationApi notificationApi,
        IUnitOfWork unitOfWork)
    {
        _teamRepository = teamRepository;
        _huntRepository = huntRepository;
        _invitationRepository = invitationRepository;
        _progressRepository = progressRepository;
        _commitmentsLoader = commitmentsLoader;
        _inviter = inviter;
        _departureRecorder = departureRecorder;
        _jobs = jobs;
        _notificationApi = notificationApi;
        _unitOfWork = unitOfWork;
    }

    // "Invite the team". Save, then schedule the deadline, then notify the invited: the job and the
    // notifications are stored outside the module's transaction, so they follow only a saved invitation.
    // The notification names the team and not the inviter, so the inviter's email is not shown.
    public async Task InviteAsync(Guid teamId, Guid touristId, InviteTeamDto invite)
    {
        var team = await _teamRepository.GetByIdAsync(teamId)
            ?? throw new NotFoundException($"Team {teamId} does not exist.");
        var hunt = await _huntRepository.GetByIdAsync(invite.HuntId)
            ?? throw new NotFoundException($"Group hunt {invite.HuntId} does not exist.");
        var activeInvitation = await _invitationRepository.GetActiveOfTeamAsync(teamId);
        var commitments = await _commitmentsLoader.LoadAsync([touristId]);
        var progress = await _progressRepository.GetAsync(hunt.Id, touristId);

        var invitation = _inviter.Invite(team, hunt, touristId, activeInvitation, commitments, progress, DateTime.UtcNow);
        _invitationRepository.Add(invitation);
        await _unitOfWork.SaveChangesAsync();

        await _jobs.ScheduleAsync(TeamInvitationJobs.Deadline, invitation.Id, invitation.ExpiresAt);
        foreach (var invitedId in invitation.InvitedIds)
        {
            await _notificationApi.SendAsync(new SendNotificationDto(
                RecipientId: invitedId,
                Type: InvitedNotificationType,
                Title: "Your team invites you",
                Text: $"{team.Name.Value} invites you to {hunt.Name}.",
                EntityId: teamId));
        }
    }

    // "Going"
    public async Task AcceptAsync(Guid invitationId, Guid touristId)
    {
        var invitation = await LoadAsync(invitationId);
        var commitments = await _commitmentsLoader.LoadAsync([touristId]);
        var progress = await _progressRepository.GetAsync(invitation.HuntId, touristId);
        var now = DateTime.UtcNow;

        _inviter.Accept(invitation, touristId, commitments, progress, now);
        await CompleteAsync(invitation, now);
    }

    // "Can't go"; the last answer may still set the invitation off or end it.
    public async Task DeclineAsync(Guid invitationId, Guid touristId)
    {
        var invitation = await LoadAsync(invitationId);
        var now = DateTime.UtcNow;

        invitation.Decline(touristId, now);
        await CompleteAsync(invitation, now);
    }

    // Save, then cancel the deadline of a finished invitation, then notify those who go, as in the
    // waiting room.
    private async Task CompleteAsync(TeamInvitation invitation, DateTime now)
    {
        var outcome = await _departureRecorder.CheckDepartureAsync(invitation, now);
        await _unitOfWork.SaveChangesAsync();

        if (outcome.Finished)
        {
            await _jobs.CancelAsync(TeamInvitationJobs.Deadline, invitation.Id);
        }
        await _departureRecorder.NotifyDepartedAsync(invitation, outcome);
    }

    private async Task<TeamInvitation> LoadAsync(Guid invitationId)
    {
        return await _invitationRepository.GetByIdAsync(invitationId)
            ?? throw new NotFoundException($"Team invitation {invitationId} does not exist.");
    }
}

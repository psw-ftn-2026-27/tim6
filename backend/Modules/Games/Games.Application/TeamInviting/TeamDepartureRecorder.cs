using Games.Application.GroupHuntRuns;
using Games.Application.GroupHunts;
using Games.Domain.GroupHuntRuns;
using Games.Domain.TeamInvitations;
using Shared.Contracts.Notifications;

namespace Games.Application.TeamInviting;

// The steps every answer and the deadline job take to check whether the invitation sets off, so they are
// written once. Its notification leads into the game, unlike the one of a group formed in a waiting room.
public sealed class TeamDepartureRecorder
{
    // Registered by the module's infrastructure under the same name.
    public const string DepartedNotificationType = "games.team-departed";

    private readonly IGroupHuntRepository _huntRepository;
    private readonly IGroupHuntRunRepository _runRepository;
    private readonly PlayerCommitmentsLoader _commitmentsLoader;
    private readonly TeamInviter _inviter;
    private readonly INotificationApi _notificationApi;

    public TeamDepartureRecorder(
        IGroupHuntRepository huntRepository,
        IGroupHuntRunRepository runRepository,
        PlayerCommitmentsLoader commitmentsLoader,
        TeamInviter inviter,
        INotificationApi notificationApi)
    {
        _huntRepository = huntRepository;
        _runRepository = runRepository;
        _commitmentsLoader = commitmentsLoader;
        _inviter = inviter;
        _notificationApi = notificationApi;
    }

    // The invitation decides; when it sets off, the run of those who go is made here and saved together
    // with the invitation by the caller's unit of work, as a run from a waiting room. A hunt that no longer
    // exists accepts no players (P3, P4, P7, P8).
    public async Task<DepartureOutcome> CheckDepartureAsync(TeamInvitation invitation, DateTime now)
    {
        var hunt = await _huntRepository.GetByIdAsync(invitation.HuntId);
        var commitments = await _commitmentsLoader.LoadAsync(invitation.AcceptorIds());

        var outcome = _inviter.CheckDeparture(invitation, commitments, hunt?.AcceptsPlayers() ?? false, now);
        if (outcome.Departed)
        {
            var run = new GroupHuntRun(hunt!, outcome.Members, now, Random.Shared);
            _runRepository.Add(run);
            invitation.RecordRun(run.Id);
        }
        return outcome;
    }

    // Called only after the run is saved; the notifications are sent outside the module's transaction.
    public async Task NotifyDepartedAsync(TeamInvitation invitation, DepartureOutcome outcome)
    {
        foreach (var memberId in outcome.Members)
        {
            await _notificationApi.SendAsync(new SendNotificationDto(
                RecipientId: memberId,
                Type: DepartedNotificationType,
                Title: "Your team is off",
                Text: "Your team set off on the group hunt. Open the game to see your clues.",
                EntityId: invitation.RunId));
        }
    }
}

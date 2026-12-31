using Games.Application.GroupHuntRuns;
using Games.Domain.GroupHuntRuns;
using Games.Domain.GroupHunts;
using Games.Domain.HuntWaitingRooms;
using Shared.Contracts.Notifications;

namespace Games.Application.GroupHuntWaiting;

// The steps every change of a waiting room takes when a group forms, used by the commands and by the
// deadline job, so they are written once.
public sealed class GroupFormationRecorder
{
    // Registered by the module's infrastructure under the same name.
    public const string GroupFormedNotificationType = "games.group-hunt-group-formed";

    private readonly IGroupHuntRunRepository _runRepository;
    private readonly INotificationApi _notificationApi;

    public GroupFormationRecorder(IGroupHuntRunRepository runRepository, INotificationApi notificationApi)
    {
        _runRepository = runRepository;
        _notificationApi = notificationApi;
    }

    // The run is saved together with the room by the caller's unit of work, so the members leave the
    // room and the run appears at once. The run unlocks the first station of the hunt as it forms.
    public void AddRunOf(GroupHunt hunt, WaitingRoomOutcome outcome, DateTime now)
    {
        if (outcome.GroupFormed)
        {
            _runRepository.Add(new GroupHuntRun(hunt, outcome.Members, now, Random.Shared));
        }
    }

    // Called only after the run is saved; the notifications are sent outside the module's
    // transaction, so a failed send leaves a saved run without a notification (P8).
    public async Task NotifyMembersAsync(HuntWaitingRoom room, WaitingRoomOutcome outcome)
    {
        foreach (var memberId in outcome.Members)
        {
            await _notificationApi.SendAsync(new SendNotificationDto(
                RecipientId: memberId,
                Type: GroupFormedNotificationType,
                Title: "Your group is ready",
                Text: "A group formed in the waiting room of your group hunt. Open the waiting room to meet the other members.",
                EntityId: room.HuntId));
        }
    }
}

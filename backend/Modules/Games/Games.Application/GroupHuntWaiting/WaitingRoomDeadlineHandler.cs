using Games.Application.GroupHunts;
using Games.Application.HuntWaitingRooms;
using Shared.Contracts.Jobs;

namespace Games.Application.GroupHuntWaiting;

// Runs when the formation deadline of a waiting room expires. The room decides what happens: it
// closes when its hunt no longer accepts players, and otherwise checks whether the deadline still
// runs and has expired, so a repeated or late run is harmless. The waiters counted are those
// counted when the job runs.
public sealed class WaitingRoomDeadlineHandler : IJobHandler
{
    private readonly IGroupHuntRepository _huntRepository;
    private readonly IHuntWaitingRoomRepository _roomRepository;
    private readonly GroupFormationRecorder _formationRecorder;
    private readonly IUnitOfWork _unitOfWork;

    public WaitingRoomDeadlineHandler(
        IGroupHuntRepository huntRepository,
        IHuntWaitingRoomRepository roomRepository,
        GroupFormationRecorder formationRecorder,
        IUnitOfWork unitOfWork)
    {
        _huntRepository = huntRepository;
        _roomRepository = roomRepository;
        _formationRecorder = formationRecorder;
        _unitOfWork = unitOfWork;
    }

    public string JobName => WaitingRoomJobs.Deadline;

    public async Task HandleAsync(Guid? entityId, DateTime scheduledFor)
    {
        var hunt = await _huntRepository.GetByIdAsync(entityId!.Value);
        var room = await _roomRepository.GetByHuntIdAsync(entityId.Value);
        if (hunt is null || room is null)
        {
            return;
        }

        var now = DateTime.UtcNow;
        var outcome = room.FormGroupAtDeadline(hunt.AcceptsPlayers(), now);
        _formationRecorder.AddRunOf(room, outcome, now);
        await _unitOfWork.SaveChangesAsync();

        await _formationRecorder.NotifyMembersAsync(room, outcome);
    }
}

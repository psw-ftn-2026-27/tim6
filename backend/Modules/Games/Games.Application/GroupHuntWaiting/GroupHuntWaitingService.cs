using Games.Application.ChallengeProgresses;
using Games.Application.Challenges;
using Games.Application.GroupHunts;
using Games.Application.HuntWaitingRooms;
using Games.Domain.Challenges;
using Games.Domain.GroupHunts;
using Games.Domain.HuntWaitingRooms;
using Shared.Contracts.Jobs;
using Shared.Domain.Exceptions;

namespace Games.Application.GroupHuntWaiting;

public sealed class GroupHuntWaitingService
{
    private readonly IGroupHuntRepository _huntRepository;
    private readonly IHuntWaitingRoomRepository _roomRepository;
    private readonly IChallengeProgressRepository _progressRepository;
    private readonly GroupHuntJoiner _joiner;
    private readonly GroupFormationRecorder _formationRecorder;
    private readonly IJobScheduler _jobs;
    private readonly IUnitOfWork _unitOfWork;

    public GroupHuntWaitingService(
        IGroupHuntRepository huntRepository,
        IHuntWaitingRoomRepository roomRepository,
        IChallengeProgressRepository progressRepository,
        GroupHuntJoiner joiner,
        GroupFormationRecorder formationRecorder,
        IJobScheduler jobs,
        IUnitOfWork unitOfWork)
    {
        _huntRepository = huntRepository;
        _roomRepository = roomRepository;
        _progressRepository = progressRepository;
        _joiner = joiner;
        _formationRecorder = formationRecorder;
        _jobs = jobs;
        _unitOfWork = unitOfWork;
    }

    public async Task JoinAsync(Guid huntId, Guid touristId, LocationDto position)
    {
        var hunt = await GetHuntAsync(huntId);
        var room = await GetOrOpenRoomAsync(hunt);
        var otherRooms = await _roomRepository.GetWithWaiterAsync(touristId);
        var progress = await _progressRepository.GetAsync(hunt.Id, touristId);
        var request = new JoinRequest(touristId, ToLocation(position), DateTime.UtcNow);

        var outcome = _joiner.Join(hunt, room, otherRooms, progress, request);
        await CompleteAsync(hunt, room, outcome, request.Moment);
    }

    // A retired hunt no longer counts its waiters, so their signals are rejected.
    public async Task SignalAsync(Guid huntId, Guid touristId, LocationDto position)
    {
        var hunt = await GetHuntAsync(huntId);
        var room = await GetRoomAsync(huntId);
        var now = DateTime.UtcNow;

        hunt.EnsureAcceptsPlayers();
        var outcome = room.Signal(touristId, ToLocation(position), now);
        await CompleteAsync(hunt, room, outcome, now);
    }

    public async Task LeaveAsync(Guid huntId, Guid touristId)
    {
        var hunt = await GetHuntAsync(huntId);
        var room = await GetRoomAsync(huntId);
        var now = DateTime.UtcNow;

        var outcome = room.Leave(touristId, now);
        await CompleteAsync(hunt, room, outcome, now);
    }

    // Save, then schedule or cancel the deadline job, then notify: the job and the notifications are
    // stored outside the module's transaction, so they follow only a saved room.
    private async Task CompleteAsync(GroupHunt hunt, HuntWaitingRoom room, WaitingRoomOutcome outcome, DateTime now)
    {
        _formationRecorder.AddRunOf(hunt, outcome, now);
        await _unitOfWork.SaveChangesAsync();

        await UpdateDeadlineJobAsync(room, outcome);
        await _formationRecorder.NotifyMembersAsync(room, outcome);
    }

    // The room decides when the deadline starts and ends; the job only follows it (P6).
    private async Task UpdateDeadlineJobAsync(HuntWaitingRoom room, WaitingRoomOutcome outcome)
    {
        if (outcome.StartedDeadline is { } deadline)
        {
            await _jobs.ScheduleAsync(WaitingRoomJobs.Deadline, room.HuntId, deadline);
        }
        else if (outcome.GroupFormed || outcome.CancelledDeadline)
        {
            await _jobs.CancelAsync(WaitingRoomJobs.Deadline, room.HuntId);
        }
    }

    // The first explorer to join opens the room; it is saved with the command.
    private async Task<HuntWaitingRoom> GetOrOpenRoomAsync(GroupHunt hunt)
    {
        var room = await _roomRepository.GetByHuntIdAsync(hunt.Id);
        if (room is not null)
        {
            return room;
        }

        room = new HuntWaitingRoom(hunt);
        _roomRepository.Add(room);
        return room;
    }

    private async Task<GroupHunt> GetHuntAsync(Guid huntId)
    {
        var hunt = await _huntRepository.GetByIdAsync(huntId);
        if (hunt is null)
        {
            throw new NotFoundException($"Group hunt {huntId} does not exist.");
        }
        return hunt;
    }

    // Nobody has joined a hunt without a room, so its signal and leave are reported like a missing hunt.
    private async Task<HuntWaitingRoom> GetRoomAsync(Guid huntId)
    {
        var room = await _roomRepository.GetByHuntIdAsync(huntId);
        if (room is null)
        {
            throw new NotFoundException($"Group hunt {huntId} has no waiting room.");
        }
        return room;
    }

    private static Location ToLocation(LocationDto position)
    {
        return new Location(position.Latitude, position.Longitude);
    }
}

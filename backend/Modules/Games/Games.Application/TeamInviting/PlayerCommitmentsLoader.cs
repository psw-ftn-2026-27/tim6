using Games.Application.GroupHuntRuns;
using Games.Application.HuntWaitingRooms;
using Games.Application.TeamInvitations;
using Games.Domain.TeamInvitations;

namespace Games.Application.TeamInviting;

// Loads what may keep the explorers busy, for the invitation, the answers, the departure and the page, so
// they all ask TeamInviter about the same things.
public sealed class PlayerCommitmentsLoader
{
    private readonly IGroupHuntRunRepository _runRepository;
    private readonly IHuntWaitingRoomRepository _roomRepository;
    private readonly ITeamInvitationRepository _invitationRepository;

    public PlayerCommitmentsLoader(
        IGroupHuntRunRepository runRepository,
        IHuntWaitingRoomRepository roomRepository,
        ITeamInvitationRepository invitationRepository)
    {
        _runRepository = runRepository;
        _roomRepository = roomRepository;
        _invitationRepository = invitationRepository;
    }

    public async Task<PlayerCommitments> LoadAsync(List<Guid> touristIds)
    {
        var runs = await _runRepository.GetInProgressWithAnyMemberAsync(touristIds);
        var rooms = await _roomRepository.GetWithAnyWaiterAsync(touristIds);
        var invitations = await _invitationRepository.GetActiveWithAnyAsync(touristIds);
        return new PlayerCommitments(runs, rooms, invitations);
    }
}

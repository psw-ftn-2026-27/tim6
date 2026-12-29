using Games.Application.GroupHunts;
using Games.Application.HuntWaitingRooms;
using Games.Domain.GroupHunts;
using Shared.Domain.Exceptions;

namespace Games.Application.GroupHuntPublishing;

public sealed class GroupHuntPublishingService
{
    private readonly IGroupHuntRepository _huntRepository;
    private readonly IHuntWaitingRoomRepository _roomRepository;
    private readonly IUnitOfWork _unitOfWork;

    public GroupHuntPublishingService(IGroupHuntRepository huntRepository, IHuntWaitingRoomRepository roomRepository,
        IUnitOfWork unitOfWork)
    {
        _huntRepository = huntRepository;
        _roomRepository = roomRepository;
        _unitOfWork = unitOfWork;
    }

    // Publishing again after retiring is the same command, so the stations are checked again.
    public async Task PublishAsync(Guid huntId)
    {
        var hunt = await GetHuntAsync(huntId);

        hunt.Publish();
        await _unitOfWork.SaveChangesAsync();
    }

    // The waiting room closes together with the hunt, so its waiters leave at once instead of when its
    // deadline job runs. A hunt nobody joined has no room.
    public async Task RetireAsync(Guid huntId)
    {
        var hunt = await GetHuntAsync(huntId);
        var room = await _roomRepository.GetByHuntIdAsync(huntId);

        hunt.Retire();
        room?.Close();
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task ArchiveAsync(Guid huntId)
    {
        var hunt = await GetHuntAsync(huntId);

        hunt.Archive();
        await _unitOfWork.SaveChangesAsync();
    }

    private async Task<GroupHunt> GetHuntAsync(Guid huntId)
    {
        return await _huntRepository.GetByIdAsync(huntId)
            ?? throw new NotFoundException($"Group hunt {huntId} does not exist.");
    }
}

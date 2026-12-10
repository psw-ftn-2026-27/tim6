using Games.Application.GroupHunts;
using Games.Domain.Challenges;
using Games.Domain.GroupHunts;
using Shared.Domain.Exceptions;

namespace Games.Application.GroupHuntAuthoring;

public sealed class GroupHuntAuthoringService
{
    private readonly IGroupHuntRepository _huntRepository;
    private readonly IUnitOfWork _unitOfWork;

    public GroupHuntAuthoringService(IGroupHuntRepository huntRepository, IUnitOfWork unitOfWork)
    {
        _huntRepository = huntRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Guid> CreateAsync(GroupHuntDetailsDto dto)
    {
        var hunt = new GroupHunt(dto.Name, dto.Description, dto.MeetingPointDescription, dto.MinGroupSize,
            dto.MaxGroupSize, dto.Xp);
        hunt.PlaceAt(new Location(dto.MeetingPoint.Latitude, dto.MeetingPoint.Longitude));

        _huntRepository.Add(hunt);
        await _unitOfWork.SaveChangesAsync();

        return hunt.Id;
    }

    public async Task EditDetailsAsync(Guid huntId, GroupHuntDetailsDto dto)
    {
        var hunt = await GetHuntAsync(huntId);

        hunt.EditDetails(dto.Name, dto.Description, dto.MeetingPointDescription, dto.MinGroupSize,
            dto.MaxGroupSize, dto.Xp);
        hunt.PlaceAt(new Location(dto.MeetingPoint.Latitude, dto.MeetingPoint.Longitude));
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task DeleteAsync(Guid huntId)
    {
        var hunt = await GetHuntAsync(huntId);

        hunt.Delete();
        _huntRepository.Remove(hunt);
        await _unitOfWork.SaveChangesAsync();
    }

    private async Task<GroupHunt> GetHuntAsync(Guid huntId)
    {
        return await _huntRepository.GetByIdAsync(huntId)
            ?? throw new NotFoundException($"Group hunt {huntId} does not exist.");
    }
}

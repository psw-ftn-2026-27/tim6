using Games.Application.Challenges;
using Games.Application.GroupHunts;
using Games.Domain.Challenges;
using Games.Domain.GroupHunts;
using Shared.Domain.Exceptions;

namespace Games.Application.GroupHuntStationAuthoring;

// A station has no repository of its own: every command loads its hunt and changes the station through it.
public sealed class GroupHuntStationAuthoringService
{
    private readonly IGroupHuntRepository _huntRepository;
    private readonly IUnitOfWork _unitOfWork;

    public GroupHuntStationAuthoringService(IGroupHuntRepository huntRepository, IUnitOfWork unitOfWork)
    {
        _huntRepository = huntRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Guid> AddStationAsync(Guid huntId, StationContentDto dto)
    {
        var hunt = await GetHuntAsync(huntId);

        var stationId = hunt.AddStation(ToContent(dto));
        await _unitOfWork.SaveChangesAsync();

        return stationId;
    }

    public async Task EditStationAsync(Guid huntId, Guid stationId, StationContentDto dto)
    {
        var hunt = await GetHuntAsync(huntId);

        hunt.EditStation(stationId, ToContent(dto));
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task RemoveStationAsync(Guid huntId, Guid stationId)
    {
        var hunt = await GetHuntAsync(huntId);

        hunt.RemoveStation(stationId);
        await _unitOfWork.SaveChangesAsync();
    }

    // The direction only picks the domain method; whether the station can move is the hunt's decision.
    public async Task MoveStationAsync(Guid huntId, Guid stationId, MoveStationDto dto)
    {
        var hunt = await GetHuntAsync(huntId);

        if (dto.Direction == StationMoveDirection.Up)
        {
            hunt.MoveStationUp(stationId);
        }
        else
        {
            hunt.MoveStationDown(stationId);
        }
        await _unitOfWork.SaveChangesAsync();
    }

    private async Task<GroupHunt> GetHuntAsync(Guid huntId)
    {
        return await _huntRepository.GetByIdAsync(huntId)
            ?? throw new NotFoundException($"Group hunt {huntId} does not exist.");
    }

    private static StationContent ToContent(StationContentDto dto)
    {
        return new StationContent(
            dto.Location is null ? null : new Location(dto.Location.Latitude, dto.Location.Longitude),
            dto.RadiusInMeters,
            dto.Photo,
            dto.Clues.Select(ToClue).ToList(),
            dto.HelpClue is null ? null : ToClue(dto.HelpClue));
    }

    private static Clue ToClue(ClueDto clue)
    {
        return new Clue(clue.Text, clue.Photo);
    }
}

using Games.Application.ChallengeMap;
using Games.Application.Challenges;
using Games.Application.GroupHuntAuthoring;
using Games.Application.GroupHuntPlaying;
using Games.Application.GroupHunts;
using Games.Application.GroupHuntWaiting;
using Games.Application.TeamInviting;
using Games.Domain.Challenges;
using Games.Domain.GroupHunts;
using Microsoft.EntityFrameworkCore;

namespace Games.Infrastructure.Persistence.GroupHunts;

internal sealed class GroupHuntReadRepository : IGroupHuntReadRepository
{
    private readonly GamesDbContext _dbContext;

    public GroupHuntReadRepository(GamesDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<List<GroupHuntSummaryDto>> GetAllAsync()
    {
        return _dbContext.GroupHunts
            .AsNoTracking()
            .OrderByDescending(hunt => hunt.CreatedAt)
            .ThenBy(hunt => hunt.Id)
            .Select(hunt => new GroupHuntSummaryDto(
                hunt.Id,
                hunt.Name,
                hunt.Description,
                hunt.Status,
                hunt.MinGroupSize,
                hunt.MaxGroupSize,
                hunt.Xp,
                hunt.Stations.Count,
                hunt.CreatedAt))
            .ToListAsync();
    }

    // JSON collections projected in a query may lose their order, so the stations are read as
    // stored and mapped to DTOs after the query.
    public async Task<GroupHuntDto?> GetAsync(Guid id)
    {
        var hunt = await _dbContext.GroupHunts
            .AsNoTracking()
            .Where(hunt => hunt.Id == id)
            .Select(hunt => new
            {
                hunt.Id, hunt.Name, hunt.Description, hunt.Location, hunt.MeetingPointDescription,
                hunt.MinGroupSize, hunt.MaxGroupSize, hunt.Xp, hunt.Status, hunt.CreatedAt, hunt.Stations
            })
            .FirstOrDefaultAsync();

        return hunt is null
            ? null
            : new GroupHuntDto(
                hunt.Id,
                hunt.Name,
                hunt.Description,
                ToLocationDto(hunt.Location),
                hunt.MeetingPointDescription,
                hunt.MinGroupSize,
                hunt.MaxGroupSize,
                hunt.Xp,
                hunt.Status,
                hunt.CreatedAt,
                hunt.Stations.OrderBy(station => station.Number).Select(ToStationDto).ToList());
    }

    public Task<List<GroupHuntOnMapDto>> GetPublishedForMapAsync(Guid touristId)
    {
        return _dbContext.GroupHunts
            .Where(hunt => hunt.Status == ChallengeStatus.Published)
            .Select(hunt => new GroupHuntOnMapDto(
                hunt.Id,
                hunt.Name,
                hunt.Description,
                hunt.MeetingPointDescription,
                hunt.MinGroupSize,
                hunt.MaxGroupSize,
                hunt.Xp,
                new LocationDto(hunt.Location!.Latitude, hunt.Location.Longitude),
                _dbContext.ChallengeProgresses.Any(progress =>
                    progress.ChallengeId == hunt.Id && progress.TouristId == touristId && progress.SolvedAt != null)))
            .ToListAsync();
    }

    public Task<WaitingRoomHuntDto?> GetForWaitingRoomAsync(Guid id)
    {
        return _dbContext.GroupHunts
            .AsNoTracking()
            .Where(hunt => hunt.Id == id && hunt.Status != ChallengeStatus.Draft)
            .Select(hunt => new WaitingRoomHuntDto(
                hunt.Id,
                hunt.Name,
                new LocationDto(hunt.Location!.Latitude, hunt.Location.Longitude),
                GroupHunt.ActivationRadius,
                hunt.MeetingPointDescription,
                hunt.MinGroupSize,
                hunt.MaxGroupSize))
            .FirstOrDefaultAsync();
    }

    public Task<RunHuntDto?> GetForRunAsync(Guid id)
    {
        return _dbContext.GroupHunts
            .AsNoTracking()
            .Where(hunt => hunt.Id == id)
            .Select(hunt => new RunHuntDto(
                hunt.Name,
                hunt.Stations
                    .OrderBy(station => station.Number)
                    .Select(station => new RunStationDto(station.Number, station.Photo))
                    .ToList()))
            .FirstOrDefaultAsync();
    }

    public Task<List<InvitableHuntDto>> GetInvitableAsync(Guid touristId, int teamSize)
    {
        return _dbContext.GroupHunts
            .AsNoTracking()
            .Where(hunt => hunt.Status == ChallengeStatus.Published
                && hunt.MinGroupSize <= teamSize
                && !_dbContext.ChallengeProgresses.Any(progress =>
                    progress.ChallengeId == hunt.Id && progress.TouristId == touristId && progress.SolvedAt != null))
            .OrderBy(hunt => hunt.Name)
            .ThenBy(hunt => hunt.Id)
            .Select(hunt => new InvitableHuntDto(hunt.Id, hunt.Name, hunt.MinGroupSize, hunt.MaxGroupSize))
            .ToListAsync();
    }

    public Task<InvitationHuntDto?> GetForInvitationAsync(Guid id)
    {
        return _dbContext.GroupHunts
            .AsNoTracking()
            .Where(hunt => hunt.Id == id)
            .Select(hunt => new InvitationHuntDto(hunt.Name, hunt.Status == ChallengeStatus.Published))
            .FirstOrDefaultAsync();
    }

    public Task<int> SumPublishedXpAsync()
    {
        return _dbContext.GroupHunts
            .Where(hunt => hunt.Status == ChallengeStatus.Published)
            .SumAsync(hunt => hunt.Xp);
    }

    private static StationDto ToStationDto(Station station)
    {
        return new StationDto(
            station.Id,
            station.Number,
            ToLocationDto(station.Location),
            station.RadiusInMeters,
            station.Photo,
            station.Clues.Select(ToClueDto).ToList(),
            station.HelpClue is null ? null : ToClueDto(station.HelpClue));
    }

    private static LocationDto? ToLocationDto(Location? location)
    {
        return location is null ? null : new LocationDto(location.Latitude, location.Longitude);
    }

    private static ClueDto ToClueDto(Clue clue)
    {
        return new ClueDto(clue.Text, clue.Photo);
    }
}

using Exploration.Application.RecordedPositions;
using Exploration.Application.TourExecutions;
using Exploration.Application.Tours;
using Exploration.Domain.RecordedPositions;
using Exploration.Domain.TourExecutions;
using Exploration.Domain.Tours;
using Shared.Domain.Exceptions;

namespace Exploration.Application.TourExecutionBrowsing;

public sealed class TourExecutionBrowsingQueries
{
    private readonly ITourExecutionReadRepository _executionReadRepository;
    private readonly ITourExecutionRepository _executionRepository;
    private readonly ITourRepository _tourRepository;
    private readonly IRecordedPositionRepository _positionRepository;
    private readonly PathDistanceCalculator _distanceCalculator;

    public TourExecutionBrowsingQueries(
        ITourExecutionReadRepository executionReadRepository,
        ITourExecutionRepository executionRepository,
        ITourRepository tourRepository,
        IRecordedPositionRepository positionRepository,
        PathDistanceCalculator distanceCalculator)
    {
        _executionReadRepository = executionReadRepository;
        _executionRepository = executionRepository;
        _tourRepository = tourRepository;
        _positionRepository = positionRepository;
        _distanceCalculator = distanceCalculator;
    }

    public Task<Guid?> GetLatestIdAsync(Guid touristId, Guid tourId)
    {
        return _executionReadRepository.GetLatestIdAsync(touristId, tourId);
    }

    public async Task<TourExecutionDetailsDto> GetDetailsAsync(Guid touristId, Guid executionId)
    {
        var execution = await _executionRepository.GetByIdAsync(executionId);
        if (execution is null || execution.TouristId != touristId)
        {
            throw new NotFoundException($"Tour execution {executionId} does not exist.");
        }
        var tour = await _tourRepository.GetByIdAsync(execution.TourId);
        if (tour is null)
        {
            throw new NotFoundException($"Tour {execution.TourId} does not exist.");
        }
        var positions = await _positionRepository.GetByExecutionIdAsync(executionId);
        var latestId = await _executionReadRepository.GetLatestIdAsync(touristId, execution.TourId);
        var isLatestForTour = execution.Id == latestId;
        var now = DateTime.UtcNow;

        return new TourExecutionDetailsDto(
            execution.Status,
            execution.StartedAt,
            ToPathSegments(positions),
            _distanceCalculator.Calculate(positions),
            tour.KeyPoints
                .OrderBy(keyPoint => keyPoint.Order)
                .Select(keyPoint => ToExecutionKeyPointDto(keyPoint, execution, now, isLatestForTour))
                .ToList());
    }

    private static List<List<LocationDto>> ToPathSegments(List<RecordedPosition> positions)
    {
        return positions
            .GroupBy(position => position.Segment)
            .OrderBy(segment => segment.Key)
            .Select(segment => segment.Select(position => ToLocationDto(position.Location)).ToList())
            .ToList();
    }

    private static ExecutionKeyPointDto ToExecutionKeyPointDto(KeyPoint keyPoint, TourExecution execution, DateTime now, bool isLatestForTour)
    {
        var completed = execution.CompletedKeyPoints.FirstOrDefault(completed => completed.KeyPointId == keyPoint.Id);
        return new ExecutionKeyPointDto(
            keyPoint.Name,
            ToLocationDto(keyPoint.Location),
            execution.GetKeyPointStatus(keyPoint.Id, now, isLatestForTour),
            completed?.ReachedAt);
    }

    private static LocationDto ToLocationDto(Location location)
    {
        return new LocationDto(location.Latitude, location.Longitude);
    }
}

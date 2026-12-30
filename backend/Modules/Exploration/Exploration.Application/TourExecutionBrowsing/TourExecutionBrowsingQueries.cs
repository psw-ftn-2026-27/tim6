using Exploration.Application.RecordedPositions;
using Exploration.Application.TourExecutions;
using Exploration.Application.Tours;
using Exploration.Domain.RecordedPositions;
using Exploration.Domain.TourExecutions;
using Exploration.Domain.Tours;
using Shared.Domain;
using Shared.Domain.Exceptions;

namespace Exploration.Application.TourExecutionBrowsing;

public sealed class TourExecutionBrowsingQueries
{
    private readonly ITourExecutionReadRepository _executionReadRepository;
    private readonly ITourExecutionRepository _executionRepository;
    private readonly ITourRepository _tourRepository;
    private readonly IRecordedPositionRepository _positionRepository;
    private readonly PathDistanceCalculator _distanceCalculator;
    private readonly ExecutionStatisticsCalculator _statisticsCalculator;

    public TourExecutionBrowsingQueries(
        ITourExecutionReadRepository executionReadRepository,
        ITourExecutionRepository executionRepository,
        ITourRepository tourRepository,
        IRecordedPositionRepository positionRepository,
        PathDistanceCalculator distanceCalculator,
        ExecutionStatisticsCalculator statisticsCalculator)
    {
        _executionReadRepository = executionReadRepository;
        _executionRepository = executionRepository;
        _tourRepository = tourRepository;
        _positionRepository = positionRepository;
        _distanceCalculator = distanceCalculator;
        _statisticsCalculator = statisticsCalculator;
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

    public async Task<PageResult<MyExecutionDto>> GetMyExecutionsAsync(Guid touristId, int page, int pageSize)
    {
        page = Math.Max(page, 1);
        pageSize = Math.Clamp(pageSize, 1, 100);

        var executions = await _executionRepository.GetPageByTouristIdAsync(touristId, page, pageSize);
        var tours = await GetToursAsync(executions.Items);
        var tourNames = tours.ToDictionary(tour => tour.Id, tour => tour.Name);
        var now = DateTime.UtcNow;

        var items = executions.Items
            .Select(execution => ToMyExecutionDto(execution, tourNames[execution.TourId], now))
            .ToList();
        return new PageResult<MyExecutionDto>(items, executions.TotalCount);
    }

    public async Task<ExecutionStatisticsDto> GetStatisticsAsync(Guid touristId)
    {
        var executions = await _executionRepository.GetAllByTouristIdAsync(touristId);
        var tours = await GetToursAsync(executions);
        var positions = await _positionRepository.GetByExecutionIdsAsync(executions.Select(execution => execution.Id).ToList());

        var statistics = _statisticsCalculator.Calculate(executions, tours, positions, DateTime.UtcNow);

        return new ExecutionStatisticsDto(
            statistics.CompletedTourCount,
            statistics.AbandonedTourCount,
            statistics.CompletionPercentage,
            statistics.TotalKilometers,
            statistics.AverageCompletedDuration?.TotalSeconds,
            statistics.FavoriteTags);
    }

    private Task<List<Tour>> GetToursAsync(List<TourExecution> executions)
    {
        return _tourRepository.GetByIdsAsync(executions.Select(execution => execution.TourId).Distinct().ToList());
    }

    private static MyExecutionDto ToMyExecutionDto(TourExecution execution, string tourName, DateTime now)
    {
        return new MyExecutionDto(
            execution.Id,
            tourName,
            execution.Status,
            execution.StartedAt,
            execution.GetDuration(now).TotalSeconds,
            execution.CompletionPercentage);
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

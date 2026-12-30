using Exploration.Application.Tours;
using Exploration.Domain.TourExecutions;

namespace Exploration.Application.TourExecutionBrowsing;

public sealed record TourExecutionDetailsDto(
    TourExecutionStatus Status,
    DateTime StartedAt,
    List<List<LocationDto>> PathSegments,
    double? DistanceInMeters,
    List<ExecutionKeyPointDto> KeyPoints);

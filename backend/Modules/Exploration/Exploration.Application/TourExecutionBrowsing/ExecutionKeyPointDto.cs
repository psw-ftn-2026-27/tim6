using Exploration.Application.Tours;
using Exploration.Domain.TourExecutions;

namespace Exploration.Application.TourExecutionBrowsing;

public sealed record ExecutionKeyPointDto(string Name, LocationDto Location, KeyPointStatus Status, DateTime? ReachedAt);

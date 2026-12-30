using Exploration.Domain.TourExecutions;

namespace Exploration.Application.TourExecutionBrowsing;

public sealed record MyExecutionDto(
    Guid Id,
    string TourName,
    TourExecutionStatus Status,
    DateTime StartedAt,
    double DurationInSeconds,
    double CompletionPercentage);

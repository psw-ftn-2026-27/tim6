using Shared.Domain.Jobs;

namespace Shared.Application.JobReading;

public sealed record ScheduledJobDto(Guid Id, string JobName, Guid? EntityId, DateTime ScheduledFor,
    ScheduledJobStatus Status, bool IsPeriodic, List<JobAttemptDto> Attempts);

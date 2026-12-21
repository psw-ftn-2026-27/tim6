namespace Shared.Application.JobReading;

public sealed record JobAttemptDto(DateTime AttemptedAt, string? Error);

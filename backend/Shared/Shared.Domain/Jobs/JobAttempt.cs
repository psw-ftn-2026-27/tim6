namespace Shared.Domain.Jobs;

public sealed record JobAttempt
{
    public DateTime AttemptedAt { get; private init; }
    public string? Error { get; private init; }

    private JobAttempt() { }

    public JobAttempt(DateTime attemptedAt, string? error)
    {
        AttemptedAt = attemptedAt;
        Error = error;
    }
}

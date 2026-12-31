namespace Social.Domain.Audiences;

/// <summary>
/// The last time a member started and the last time they completed the announced tour, null when it never happened.
/// </summary>
public sealed record TourActivity(Guid MemberId, DateTime? LastStartedAt, DateTime? LastCompletedAt);

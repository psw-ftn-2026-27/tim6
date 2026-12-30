namespace Social.Application.TripScheduling;

// The coordinates are missing when the activity has no point on the map.
public sealed record ScheduledActivityDto(
    Guid ProposalId,
    DateOnly Date,
    TimeOnly StartTime,
    string? Name,
    double? Latitude,
    double? Longitude);

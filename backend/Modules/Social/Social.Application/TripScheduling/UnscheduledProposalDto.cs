namespace Social.Application.TripScheduling;

// The coordinates are missing when the activity has no point on the map.
public sealed record UnscheduledProposalDto(
    Guid ProposalId,
    string? Name,
    double? Latitude,
    double? Longitude,
    int VoteCount);

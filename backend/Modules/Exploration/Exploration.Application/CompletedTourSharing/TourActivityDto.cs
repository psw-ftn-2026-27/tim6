namespace Exploration.Application.CompletedTourSharing;

public sealed record TourActivityDto(Guid TouristId, DateTime LastStartedAt, DateTime? LastCompletedAt);

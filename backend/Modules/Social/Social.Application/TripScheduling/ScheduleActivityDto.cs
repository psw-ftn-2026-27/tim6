namespace Social.Application.TripScheduling;

public sealed record ScheduleActivityDto(Guid ProposalId, DateOnly Date, TimeOnly StartTime);

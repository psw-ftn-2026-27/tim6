using Social.Application.Trips;

namespace Social.Application.TripScheduling;

public sealed record TripScheduleDto(
    DateOnly StartDate,
    DateOnly EndDate,
    DestinationDto Destination,
    List<ScheduledActivityDto> ScheduledActivities,
    List<UnscheduledProposalDto> UnscheduledProposals);

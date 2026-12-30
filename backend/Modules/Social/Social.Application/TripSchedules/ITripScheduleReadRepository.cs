using Social.Application.TripScheduling;

namespace Social.Application.TripSchedules;

public interface ITripScheduleReadRepository
{
    Task<List<ScheduledActivityDto>> GetActivitiesAsync(Guid tripId);
}

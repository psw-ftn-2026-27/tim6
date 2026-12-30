using Social.Domain.TripSchedules;

namespace Social.Application.TripSchedules;

public interface ITripScheduleRepository
{
    Task<TripSchedule?> GetByTripAsync(Guid tripId);
    void Add(TripSchedule schedule);
    void Remove(TripSchedule schedule);
}

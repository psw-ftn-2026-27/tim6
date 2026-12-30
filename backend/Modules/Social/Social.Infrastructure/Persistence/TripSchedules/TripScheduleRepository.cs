using Microsoft.EntityFrameworkCore;
using Social.Application.TripSchedules;
using Social.Domain.TripSchedules;

namespace Social.Infrastructure.Persistence.TripSchedules;

internal sealed class TripScheduleRepository : ITripScheduleRepository
{
    private readonly SocialDbContext _dbContext;

    public TripScheduleRepository(SocialDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<TripSchedule?> GetByTripAsync(Guid tripId)
    {
        return _dbContext.TripSchedules.FirstOrDefaultAsync(schedule => schedule.TripId == tripId);
    }

    public void Add(TripSchedule schedule)
    {
        _dbContext.TripSchedules.Add(schedule);
    }

    public void Remove(TripSchedule schedule)
    {
        _dbContext.TripSchedules.Remove(schedule);
    }
}

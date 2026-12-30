using Microsoft.EntityFrameworkCore;
using Social.Application.TripScheduling;
using Social.Application.TripSchedules;

namespace Social.Infrastructure.Persistence.TripSchedules;

internal sealed class TripScheduleReadRepository : ITripScheduleReadRepository
{
    private readonly SocialDbContext _dbContext;

    public TripScheduleReadRepository(SocialDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    // Activities that start at the same time are ordered by proposal, so their order does not change between requests.
    public Task<List<ScheduledActivityDto>> GetActivitiesAsync(Guid tripId)
    {
        return _dbContext.TripSchedules
            .Where(schedule => schedule.TripId == tripId)
            .SelectMany(schedule => schedule.Activities)
            .OrderBy(activity => activity.Start.Date)
            .ThenBy(activity => activity.Start.Time)
            .ThenBy(activity => activity.ProposalId)
            .Select(activity => new ScheduledActivityDto(
                activity.ProposalId, activity.Start.Date, activity.Start.Time, null, null, null))
            .ToListAsync();
    }
}

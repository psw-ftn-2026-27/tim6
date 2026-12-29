using Exploration.Application.CompletedTourSharing;
using Exploration.Application.TourExecuting;
using Exploration.Application.TourExecutions;
using Exploration.Application.Tours;
using Exploration.Domain.TourExecutions;
using Microsoft.EntityFrameworkCore;

namespace Exploration.Infrastructure.Persistence.TourExecutions;

internal sealed class TourExecutionReadRepository : ITourExecutionReadRepository
{
    private readonly ExplorationDbContext _dbContext;

    public TourExecutionReadRepository(ExplorationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<Guid?> GetLatestIdAsync(Guid touristId, Guid tourId)
    {
        return _dbContext.TourExecutions
            .Where(execution => execution.TouristId == touristId && execution.TourId == tourId)
            .OrderByDescending(execution => execution.StartedAt)
            .Select(execution => (Guid?)execution.Id)
            .FirstOrDefaultAsync();
    }

    public Task<List<UnlockedKeyPointDto>> GetUnlockedSecretsAsync(Guid touristId, Guid tourId)
    {
        var touristsExecutions = _dbContext.TourExecutions
            .Where(execution => execution.TouristId == touristId && execution.TourId == tourId);

        return _dbContext.Tours
            .Where(tour => tour.Id == tourId)
            .SelectMany(tour => tour.KeyPoints)
            .Where(keyPoint => touristsExecutions.Any(execution =>
                execution.CompletedKeyPoints.Any(completed => completed.KeyPointId == keyPoint.Id)))
            .OrderBy(keyPoint => keyPoint.Order)
            .Select(keyPoint => new UnlockedKeyPointDto(
                keyPoint.Name,
                new LocationDto(keyPoint.Location.Latitude, keyPoint.Location.Longitude),
                keyPoint.Secret))
            .ToListAsync();
    }

    public Task<List<CompletedTourDto>> GetCompletedToursByUsersAsync(List<Guid> userIds)
    {
        return _dbContext.TourExecutions
            .Where(execution => userIds.Contains(execution.TouristId)
                && execution.Status == TourExecutionStatus.Completed)
            .GroupBy(execution => new { execution.TouristId, execution.TourId })
            .Select(group => new
            {
                group.Key.TouristId,
                group.Key.TourId,
                CompletedAt = group.Max(execution => execution.EndedAt)
            })
            .Join(_dbContext.Tours,
                completed => completed.TourId,
                tour => tour.Id,
                (completed, tour) => new CompletedTourDto(
                    completed.TouristId, tour.Id, tour.Name, tour.Tags, tour.AuthorId, completed.CompletedAt!.Value))
            .ToListAsync();
    }

    public Task<List<Guid>> GetUserIdsWithCompletedTourTaggedAsync(List<string> tags)
    {
        return _dbContext.TourExecutions
            .Where(execution => execution.Status == TourExecutionStatus.Completed)
            .Where(execution => _dbContext.Tours.Any(tour => tour.Id == execution.TourId
                && tour.Tags.Any(tourTag => tags.Any(requestedTag =>
                    requestedTag.Trim().ToLower() == tourTag.Trim().ToLower()))))
            .Select(execution => execution.TouristId)
            .Distinct()
            .ToListAsync();
    }

    public Task<List<TourActivityDto>> GetActivityByUsersAsync(Guid tourId, List<Guid> userIds)
    {
        return _dbContext.TourExecutions
            .Where(execution => execution.TourId == tourId && userIds.Contains(execution.TouristId))
            .GroupBy(execution => execution.TouristId)
            .Select(group => new TourActivityDto(
                group.Key,
                group.Max(execution => execution.StartedAt),
                group.Where(execution => execution.Status == TourExecutionStatus.Completed)
                    .Max(execution => execution.EndedAt)))
            .ToListAsync();
    }
}

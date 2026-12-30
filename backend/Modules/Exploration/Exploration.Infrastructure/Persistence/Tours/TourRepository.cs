using Exploration.Application.Tours;
using Exploration.Domain.Tours;
using Microsoft.EntityFrameworkCore;

namespace Exploration.Infrastructure.Persistence.Tours;

internal sealed class TourRepository : ITourRepository
{
    private readonly ExplorationDbContext _dbContext;

    public TourRepository(ExplorationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<Tour?> GetByIdAsync(Guid id)
    {
        return _dbContext.Tours.FirstOrDefaultAsync(tour => tour.Id == id);
    }

    public Task<List<Tour>> GetByIdsAsync(List<Guid> ids)
    {
        return _dbContext.Tours
            .Where(tour => ids.Contains(tour.Id))
            .ToListAsync();
    }

    public Task<bool> ExistsForQuestionnaireAsync(Guid questionnaireId)
    {
        return _dbContext.Tours.AnyAsync(tour => tour.QuestionnaireId == questionnaireId);
    }

    public Task<List<Tour>> GetPublishedWithKeyPointWithinAsync(
        DateTime startsAt, DateTime endsBefore,
        double minLatitude, double maxLatitude, double minLongitude, double maxLongitude)
    {
        return _dbContext.Tours
            .Where(tour => tour.PublishedAt >= startsAt && tour.PublishedAt < endsBefore
                && tour.KeyPoints.Any(keyPoint =>
                    keyPoint.Location.Latitude >= minLatitude && keyPoint.Location.Latitude <= maxLatitude
                    && keyPoint.Location.Longitude >= minLongitude && keyPoint.Location.Longitude <= maxLongitude))
            .ToListAsync();
    }

    public void Add(Tour tour)
    {
        _dbContext.Tours.Add(tour);
    }
}

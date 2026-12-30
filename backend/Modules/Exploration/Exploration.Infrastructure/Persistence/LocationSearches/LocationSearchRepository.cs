using Exploration.Application.LocationSearches;
using Exploration.Domain.LocationSearches;
using Microsoft.EntityFrameworkCore;

namespace Exploration.Infrastructure.Persistence.LocationSearches;

internal sealed class LocationSearchRepository : ILocationSearchRepository
{
    private readonly ExplorationDbContext _dbContext;

    public LocationSearchRepository(ExplorationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public void Add(LocationSearch search)
    {
        _dbContext.LocationSearches.Add(search);
    }

    public Task<List<LocationSearch>> GetWithinAsync(
        DateTime startsAt, DateTime endsBefore,
        double minLatitude, double maxLatitude, double minLongitude, double maxLongitude)
    {
        return _dbContext.LocationSearches
            .Where(search => search.SearchedAt >= startsAt && search.SearchedAt < endsBefore
                && search.Center.Latitude >= minLatitude && search.Center.Latitude <= maxLatitude
                && search.Center.Longitude >= minLongitude && search.Center.Longitude <= maxLongitude)
            .ToListAsync();
    }
}

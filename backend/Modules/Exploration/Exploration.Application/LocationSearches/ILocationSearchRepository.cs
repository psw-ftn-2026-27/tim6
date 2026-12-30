using Exploration.Domain.LocationSearches;

namespace Exploration.Application.LocationSearches;

public interface ILocationSearchRepository
{
    void Add(LocationSearch search);

    Task<List<LocationSearch>> GetWithinAsync(
        DateTime startsAt, DateTime endsBefore,
        double minLatitude, double maxLatitude, double minLongitude, double maxLongitude);
}

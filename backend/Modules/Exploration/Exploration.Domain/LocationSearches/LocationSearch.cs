using Exploration.Domain.Tours;
using Shared.Domain;
using Shared.Domain.Exceptions;

namespace Exploration.Domain.LocationSearches;

public sealed class LocationSearch : AggregateRoot
{
    public Location Center { get; private set; }
    public SearchRadius Radius { get; private set; }
    public SearchFilters Filters { get; private set; }
    public int ResultCount { get; private set; }
    public DateTime SearchedAt { get; private set; }

    private LocationSearch()
    {
        Center = null!;
        Radius = null!;
        Filters = null!;
    }

    public LocationSearch(Location center, SearchRadius radius, SearchFilters filters, int resultCount)
        : base(Guid.NewGuid())
    {
        if (resultCount < 0)
        {
            throw new DomainException("A search cannot have a negative number of results.");
        }

        Center = center;
        Radius = radius;
        Filters = filters;
        ResultCount = resultCount;
        SearchedAt = DateTime.UtcNow;
    }
}

using Exploration.Domain.Tours;

namespace Exploration.Domain.LocationSearches;

public sealed record DemandArea(Location Center, SearchRadius Radius)
{
    public bool Contains(Location location)
    {
        return Radius.Covers(Center.DistanceTo(location));
    }
}

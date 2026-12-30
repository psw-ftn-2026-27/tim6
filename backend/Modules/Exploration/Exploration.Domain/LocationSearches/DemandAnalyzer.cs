using Exploration.Domain.Tours;
using Shared.Domain.Exceptions;

namespace Exploration.Domain.LocationSearches;

public sealed class DemandAnalyzer
{
    private const int MinSearchCountForHighlight = 10;
    private const double HighlightedAverageResultCountBelow = 3;
    private const int DaysInWeek = 7;

    public DemandSummary AnalyzeArea(List<LocationSearch> searches, DemandArea area, DemandPeriod period)
    {
        var searchesInArea = searches
            .Where(search => area.Contains(search.Center) && period.Contains(search.SearchedAt))
            .ToList();

        return Summarize(searchesInArea);
    }

    public List<HighlightedZone> HighlightZones(List<LocationSearch> searches, DemandPeriod period)
    {
        return searches
            .Where(search => period.Contains(search.SearchedAt))
            .GroupBy(search => new DemandZone(search.Center))
            .Where(zone => zone.Count() >= MinSearchCountForHighlight
                && zone.Average(search => search.ResultCount) < HighlightedAverageResultCountBelow)
            .Select(zone => new HighlightedZone(zone.Key, zone.Count()))
            .ToList();
    }

    public ZoneDemand DescribeZone(List<LocationSearch> searches, DemandZone zone, DemandPeriod period)
    {
        var searchesInZone = searches
            .Where(search => new DemandZone(search.Center) == zone && period.Contains(search.SearchedAt))
            .ToList();
        var weeks = period.Weeks()
            .Select(monday => new WeeklyDemand(monday, searchesInZone.Count(search => IsInWeek(search, monday))))
            .ToList();

        return new ZoneDemand(zone, Summarize(searchesInZone), weeks);
    }

    public List<DemandZone> FindCoveredZones(List<TourPublication> tours, DemandPeriod period)
    {
        return tours
            .Where(tour => period.Contains(tour.PublishedAt))
            .SelectMany(PublicKeyPointLocations)
            .Select(location => new DemandZone(location))
            .Distinct()
            .ToList();
    }

    public ZoneCoverage DescribeCoverage(
        DemandZone zone, List<TourPublication> tours, List<SearchMoment> searches, DemandPeriod period)
    {
        var publicationsInZone = tours
            .Where(tour => period.Contains(tour.PublishedAt)
                && PublicKeyPointLocations(tour).Any(location => new DemandZone(location) == zone))
            .ToList();
        if (publicationsInZone.Count == 0)
        {
            throw new DomainException("The zone has no tour published in the period.");
        }

        var firstPublishedAt = publicationsInZone.Min(tour => tour.PublishedAt);
        var searchesInZone = searches
            .Where(search => new DemandZone(search.Center) == zone && period.Contains(search.SearchedAt))
            .ToList();

        return new ZoneCoverage(
            zone,
            firstPublishedAt,
            searchesInZone.Count(search => search.SearchedAt < firstPublishedAt),
            searchesInZone.Count(search => search.SearchedAt >= firstPublishedAt));
    }

    // A key point hidden until purchase is never revealed, so it does not cover a zone.
    private static IEnumerable<Location> PublicKeyPointLocations(TourPublication tour)
    {
        return tour.KeyPoints
            .Where(keyPoint => keyPoint.IsVisibleWithoutPurchase)
            .Select(keyPoint => keyPoint.Location);
    }

    private static bool IsInWeek(LocationSearch search, DateOnly monday)
    {
        var day = DateOnly.FromDateTime(search.SearchedAt);
        return day >= monday && day < monday.AddDays(DaysInWeek);
    }

    private static DemandSummary Summarize(List<LocationSearch> searches)
    {
        double? averageResultCount = searches.Count == 0 ? null : searches.Average(search => search.ResultCount);

        return new DemandSummary(
            searches.Count,
            averageResultCount,
            MostCommon(searches.SelectMany(search => search.Filters.Difficulties), difficulty => difficulty.ToString()),
            MostCommon(searches.SelectMany(search => search.Filters.Tags), tag => tag),
            MostCommon(
                searches
                    .Select(search => search.Filters.PriceRange)
                    .Where(range => range.Minimum is not null || range.Maximum is not null),
                range => (range.Minimum, range.Maximum)));
    }

    private static List<T> MostCommon<T, TTieOrder>(IEnumerable<T> values, Func<T, TTieOrder> tieOrder)
    {
        return values
            .GroupBy(value => value)
            .OrderByDescending(group => group.Count())
            .ThenBy(group => tieOrder(group.Key))
            .Take(DemandSummary.MaxMostCommonValues)
            .Select(group => group.Key)
            .ToList();
    }
}

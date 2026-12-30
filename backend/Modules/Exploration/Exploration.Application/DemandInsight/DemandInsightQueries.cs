using AutoMapper;
using Exploration.Application.LocationSearches;
using Exploration.Application.Tours;
using Exploration.Domain.LocationSearches;
using Exploration.Domain.Tours;

namespace Exploration.Application.DemandInsight;

public sealed class DemandInsightQueries
{
    private const double KilometersPerDegree = 111;
    private const double MinLongitudeCosine = 0.01;
    private const double ZoneHeightInDegrees = 1 / KilometersPerDegree;

    private readonly ILocationSearchRepository _locationSearchRepository;
    private readonly ITourRepository _tourRepository;
    private readonly DemandAnalyzer _demandAnalyzer;
    private readonly IMapper _mapper;

    public DemandInsightQueries(
        ILocationSearchRepository locationSearchRepository,
        ITourRepository tourRepository,
        DemandAnalyzer demandAnalyzer,
        IMapper mapper)
    {
        _locationSearchRepository = locationSearchRepository;
        _tourRepository = tourRepository;
        _demandAnalyzer = demandAnalyzer;
        _mapper = mapper;
    }

    public async Task<List<HighlightedZoneDto>> GetHighlightedZonesAsync(
        DateOnly from, DateOnly to, double south, double west, double north, double east)
    {
        var period = new DemandPeriod(from, to);

        var zoneWidth = WidestZoneWidthInDegrees(south, north);
        var searches = await _locationSearchRepository.GetWithinAsync(
            period.StartsAt, period.EndsBefore,
            south - ZoneHeightInDegrees, north + ZoneHeightInDegrees, west - zoneWidth, east + zoneWidth);

        return _mapper.Map<List<HighlightedZoneDto>>(_demandAnalyzer.HighlightZones(searches, period));
    }

    public async Task<DemandSummaryDto> GetAreaDemandAsync(
        double latitude, double longitude, int radiusKilometers, DateOnly from, DateOnly to)
    {
        var period = new DemandPeriod(from, to);
        var area = new DemandArea(new Location(latitude, longitude), new SearchRadius(radiusKilometers));

        var latitudeDelta = area.Radius.Kilometers / KilometersPerDegree;
        var longitudeDelta = area.Radius.Kilometers
            / (KilometersPerDegree * Math.Max(Math.Cos(latitude * Math.PI / 180), MinLongitudeCosine));
        var searches = await _locationSearchRepository.GetWithinAsync(
            period.StartsAt, period.EndsBefore,
            latitude - latitudeDelta, latitude + latitudeDelta,
            longitude - longitudeDelta, longitude + longitudeDelta);

        return _mapper.Map<DemandSummaryDto>(_demandAnalyzer.AnalyzeArea(searches, area, period));
    }

    public async Task<ZoneDemandDto> GetZoneDetailsAsync(int row, int column, DateOnly from, DateOnly to)
    {
        var period = new DemandPeriod(from, to);
        var zone = new DemandZone(row, column);

        var searches = await _locationSearchRepository.GetWithinAsync(
            period.StartsAt, period.EndsBefore, zone.South, zone.North, zone.West, zone.East);

        return _mapper.Map<ZoneDemandDto>(_demandAnalyzer.DescribeZone(searches, zone, period));
    }

    public async Task<DemandTourSuggestionDto> GetZoneTourSuggestionAsync(int row, int column, DateOnly from, DateOnly to)
    {
        var period = new DemandPeriod(from, to);
        var zone = new DemandZone(row, column);

        var searches = await _locationSearchRepository.GetWithinAsync(
            period.StartsAt, period.EndsBefore, zone.South, zone.North, zone.West, zone.East);

        var summary = _demandAnalyzer.DescribeZone(searches, zone, period).Summary;
        return _mapper.Map<DemandTourSuggestionDto>(summary.SuggestTour());
    }

    public async Task<List<DemandZoneDto>> GetCoveredZonesAsync(
        DateOnly from, DateOnly to, double south, double west, double north, double east)
    {
        var period = new DemandPeriod(from, to);

        var zoneWidth = WidestZoneWidthInDegrees(south, north);
        var tours = await _tourRepository.GetPublishedWithKeyPointWithinAsync(
            period.StartsAt, period.EndsBefore,
            south - ZoneHeightInDegrees, north + ZoneHeightInDegrees, west - zoneWidth, east + zoneWidth);

        return _mapper.Map<List<DemandZoneDto>>(_demandAnalyzer.FindCoveredZones(ToPublications(tours), period));
    }

    public async Task<ZoneCoverageDto> GetZoneCoverageAsync(int row, int column, DateOnly from, DateOnly to)
    {
        var period = new DemandPeriod(from, to);
        var zone = new DemandZone(row, column);

        var tours = await _tourRepository.GetPublishedWithKeyPointWithinAsync(
            period.StartsAt, period.EndsBefore, zone.South, zone.North, zone.West, zone.East);
        var searches = await _locationSearchRepository.GetWithinAsync(
            period.StartsAt, period.EndsBefore, zone.South, zone.North, zone.West, zone.East);
        var searchMoments = searches.Select(search => new SearchMoment(search.Center, search.SearchedAt)).ToList();

        return _mapper.Map<ZoneCoverageDto>(
            _demandAnalyzer.DescribeCoverage(zone, ToPublications(tours), searchMoments, period));
    }

    private static List<TourPublication> ToPublications(List<Tour> tours)
    {
        return tours
            .Select(tour => new TourPublication(
                tour.PublishedAt!.Value,
                tour.KeyPoints
                    .Select(keyPoint => new PublishedKeyPoint(keyPoint.Location, keyPoint.IsVisibleWithoutPurchase))
                    .ToList()))
            .ToList();
    }

    // A zone cut by the edge of the map is counted whole: the bounds grow by one zone on each side,
    // as wide as the widest zone in the visible rows.
    private static double WidestZoneWidthInDegrees(double south, double north)
    {
        var widestLatitude = Math.Max(Math.Abs(south), Math.Abs(north)) + ZoneHeightInDegrees;
        return ZoneHeightInDegrees / Math.Max(Math.Cos(Math.Min(widestLatitude, 90) * Math.PI / 180), MinLongitudeCosine);
    }
}

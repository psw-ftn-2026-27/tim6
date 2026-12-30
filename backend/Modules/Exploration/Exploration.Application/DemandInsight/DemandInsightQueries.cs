using AutoMapper;
using Exploration.Application.LocationSearches;
using Exploration.Domain.LocationSearches;
using Exploration.Domain.Tours;

namespace Exploration.Application.DemandInsight;

public sealed class DemandInsightQueries
{
    private const double KilometersPerDegree = 111;
    private const double MinLongitudeCosine = 0.01;

    private readonly ILocationSearchRepository _locationSearchRepository;
    private readonly DemandAnalyzer _demandAnalyzer;
    private readonly IMapper _mapper;

    public DemandInsightQueries(
        ILocationSearchRepository locationSearchRepository,
        DemandAnalyzer demandAnalyzer,
        IMapper mapper)
    {
        _locationSearchRepository = locationSearchRepository;
        _demandAnalyzer = demandAnalyzer;
        _mapper = mapper;
    }

    public async Task<List<HighlightedZoneDto>> GetHighlightedZonesAsync(
        DateOnly from, DateOnly to, double south, double west, double north, double east)
    {
        var period = new DemandPeriod(from, to);

        // A zone cut by the edge of the map is counted whole: the bounds grow by one zone on each side.
        var zoneHeight = 1 / KilometersPerDegree;
        var widestLatitude = Math.Max(Math.Abs(south), Math.Abs(north)) + zoneHeight;
        var zoneWidth = zoneHeight / Math.Max(Math.Cos(Math.Min(widestLatitude, 90) * Math.PI / 180), MinLongitudeCosine);
        var searches = await _locationSearchRepository.GetWithinAsync(
            period.StartsAt, period.EndsBefore,
            south - zoneHeight, north + zoneHeight, west - zoneWidth, east + zoneWidth);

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
}

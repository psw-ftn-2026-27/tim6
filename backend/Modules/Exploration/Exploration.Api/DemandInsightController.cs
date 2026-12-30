using Exploration.Application.DemandInsight;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Exploration.Api;

[ApiController]
[Route("api/exploration/demand")]
[Authorize(Roles = "explorer")]
public sealed class DemandInsightController : ControllerBase
{
    private readonly DemandInsightQueries _demandInsightQueries;

    public DemandInsightController(DemandInsightQueries demandInsightQueries)
    {
        _demandInsightQueries = demandInsightQueries;
    }

    [HttpGet("zones")]
    public async Task<ActionResult<List<HighlightedZoneDto>>> GetHighlightedZones(
        [FromQuery] DateOnly from,
        [FromQuery] DateOnly to,
        [FromQuery] double south,
        [FromQuery] double west,
        [FromQuery] double north,
        [FromQuery] double east)
    {
        return await _demandInsightQueries.GetHighlightedZonesAsync(from, to, south, west, north, east);
    }

    [HttpGet("area")]
    public async Task<ActionResult<DemandSummaryDto>> GetAreaDemand(
        [FromQuery] double latitude,
        [FromQuery] double longitude,
        [FromQuery] int radiusKilometers,
        [FromQuery] DateOnly from,
        [FromQuery] DateOnly to)
    {
        return await _demandInsightQueries.GetAreaDemandAsync(latitude, longitude, radiusKilometers, from, to);
    }

    [HttpGet("zones/{row:int}/{column:int}")]
    public async Task<ActionResult<ZoneDemandDto>> GetZoneDetails(
        int row,
        int column,
        [FromQuery] DateOnly from,
        [FromQuery] DateOnly to)
    {
        return await _demandInsightQueries.GetZoneDetailsAsync(row, column, from, to);
    }

    [HttpGet("zones/{row:int}/{column:int}/tour-suggestion")]
    public async Task<ActionResult<DemandTourSuggestionDto>> GetZoneTourSuggestion(
        int row,
        int column,
        [FromQuery] DateOnly from,
        [FromQuery] DateOnly to)
    {
        return await _demandInsightQueries.GetZoneTourSuggestionAsync(row, column, from, to);
    }

    [HttpGet("zones/covered")]
    public async Task<ActionResult<List<DemandZoneDto>>> GetCoveredZones(
        [FromQuery] DateOnly from,
        [FromQuery] DateOnly to,
        [FromQuery] double south,
        [FromQuery] double west,
        [FromQuery] double north,
        [FromQuery] double east)
    {
        return await _demandInsightQueries.GetCoveredZonesAsync(from, to, south, west, north, east);
    }

    [HttpGet("zones/{row:int}/{column:int}/coverage")]
    public async Task<ActionResult<ZoneCoverageDto>> GetZoneCoverage(
        int row,
        int column,
        [FromQuery] DateOnly from,
        [FromQuery] DateOnly to)
    {
        return await _demandInsightQueries.GetZoneCoverageAsync(row, column, from, to);
    }
}

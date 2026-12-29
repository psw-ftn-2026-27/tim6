using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shared.Api;
using Social.Application.TripReading;

namespace Social.Api;

[ApiController]
[Route("api/social/trips")]
[Authorize(Roles = "explorer")]
public sealed class TripReadingController : ControllerBase
{
    private readonly TripReadingQueries _readingQueries;

    public TripReadingController(TripReadingQueries readingQueries)
    {
        _readingQueries = readingQueries;
    }

    [HttpGet("mine")]
    public async Task<ActionResult<List<MyTripDto>>> GetMine()
    {
        return await _readingQueries.GetMyTripsAsync(User.GetUserId());
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<TripDto>> GetById(Guid id)
    {
        return await _readingQueries.GetByIdAsync(id, User.GetUserId());
    }
}

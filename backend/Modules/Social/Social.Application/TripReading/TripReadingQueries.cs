using Shared.Domain.Exceptions;
using Social.Application.Trips;

namespace Social.Application.TripReading;

public sealed class TripReadingQueries
{
    private readonly ITripReadRepository _tripReadRepository;

    public TripReadingQueries(ITripReadRepository tripReadRepository)
    {
        _tripReadRepository = tripReadRepository;
    }

    public Task<List<MyTripDto>> GetMyTripsAsync(Guid userId)
    {
        return _tripReadRepository.GetByMemberAsync(userId);
    }

    // A user who is not a member gets the same answer as for a trip that does not exist,
    // so another group's trip is not revealed.
    public async Task<TripDto> GetByIdAsync(Guid id, Guid userId)
    {
        var trip = await _tripReadRepository.GetByIdForMemberAsync(id, userId);
        if (trip is null)
        {
            throw new NotFoundException($"Trip {id} does not exist.");
        }

        return trip;
    }
}

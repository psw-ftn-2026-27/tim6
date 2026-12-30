using Identity.Contracts;
using Shared.Domain.Exceptions;
using Social.Application.Trips;

namespace Social.Application.TripReading;

public sealed class TripReadingQueries
{
    private readonly ITripReadRepository _tripReadRepository;
    private readonly IIdentityApi _identityApi;

    public TripReadingQueries(ITripReadRepository tripReadRepository, IIdentityApi identityApi)
    {
        _tripReadRepository = tripReadRepository;
        _identityApi = identityApi;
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

        return trip with { Members = await AddEmailsAsync(trip.Members) };
    }

    public Task<List<Guid>> GetTripCompanionsAsync(Guid userId, DateOnly date)
    {
        return _tripReadRepository.GetCompanionIdsAsync(userId, date);
    }

    private async Task<List<TripMemberDto>> AddEmailsAsync(List<TripMemberDto> members)
    {
        var users = await _identityApi.GetUsersByIdsAsync(members.Select(member => member.UserId));

        return members
            .Select(member => member with { Email = users.GetValueOrDefault(member.UserId)?.Email })
            .ToList();
    }
}

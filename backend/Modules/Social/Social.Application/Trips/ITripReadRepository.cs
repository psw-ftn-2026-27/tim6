using Social.Application.TripInvitations;
using Social.Application.TripMembership;
using Social.Application.TripReading;

namespace Social.Application.Trips;

public interface ITripReadRepository
{
    Task<List<MyTripDto>> GetByMemberAsync(Guid userId);
    Task<TripDto?> GetByIdForMemberAsync(Guid id, Guid userId);
    Task<List<TripInvitationDto>> GetInvitationsAsync(Guid tripId);
    Task<List<ReceivedTripInvitationDto>> GetInvitationsForUserAsync(Guid userId);
    Task<List<Guid>> GetCompanionIdsAsync(Guid userId, DateOnly date);
}

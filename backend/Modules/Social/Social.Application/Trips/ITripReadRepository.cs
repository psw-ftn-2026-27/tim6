using Social.Application.TripReading;

namespace Social.Application.Trips;

public interface ITripReadRepository
{
    Task<List<MyTripDto>> GetByMemberAsync(Guid userId);
    Task<TripDto?> GetByIdForMemberAsync(Guid id, Guid userId);
}

using Shared.Domain.Exceptions;
using Social.Application.ActivityProposals;
using Social.Application.Trips;
using Social.Application.TripSchedules;
using Social.Domain.Trips;

namespace Social.Application.TripAuthoring;

public sealed class TripAuthoringService
{
    private readonly ITripRepository _tripRepository;
    private readonly IActivityProposalRepository _proposalRepository;
    private readonly ITripScheduleRepository _scheduleRepository;
    private readonly TripFriendInviter _friendInviter;
    private readonly IUnitOfWork _unitOfWork;

    public TripAuthoringService(
        ITripRepository tripRepository,
        IActivityProposalRepository proposalRepository,
        ITripScheduleRepository scheduleRepository,
        TripFriendInviter friendInviter,
        IUnitOfWork unitOfWork)
    {
        _tripRepository = tripRepository;
        _proposalRepository = proposalRepository;
        _scheduleRepository = scheduleRepository;
        _friendInviter = friendInviter;
        _unitOfWork = unitOfWork;
    }

    public async Task<Guid> CreateAsync(Guid userId, CreateTripDto dto)
    {
        var destination = new Destination(dto.Destination.Name, dto.Destination.Latitude, dto.Destination.Longitude);
        var period = new TripPeriod(dto.StartDate, dto.EndDate);
        var trip = new Trip(userId, dto.Name, destination, period, Today());

        foreach (var inviteeId in dto.InviteeIds ?? [])
        {
            await _friendInviter.InviteAsync(trip, userId, inviteeId);
        }
        _tripRepository.Add(trip);
        await _unitOfWork.SaveChangesAsync();

        return trip.Id;
    }

    public async Task UpdateAsync(Guid tripId, Guid userId, UpdateTripDto dto)
    {
        var trip = await GetTripAsync(tripId);

        trip.Update(userId, dto.Name, new TripPeriod(dto.StartDate, dto.EndDate), Today());
        var schedule = await _scheduleRepository.GetByTripAsync(tripId);
        schedule?.RemoveOutside(trip.Period);
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task DeleteAsync(Guid tripId, Guid userId)
    {
        var trip = await GetTripAsync(tripId);

        trip.Delete(userId);
        var proposals = await _proposalRepository.GetByTripAsync(tripId);
        _proposalRepository.RemoveRange(proposals);
        var schedule = await _scheduleRepository.GetByTripAsync(tripId);
        if (schedule is not null)
        {
            _scheduleRepository.Remove(schedule);
        }
        _tripRepository.Remove(trip);
        await _unitOfWork.SaveChangesAsync();
    }

    private async Task<Trip> GetTripAsync(Guid tripId)
    {
        var trip = await _tripRepository.GetByIdAsync(tripId);
        if (trip is null)
        {
            throw new NotFoundException($"Trip {tripId} does not exist.");
        }
        return trip;
    }

    private static DateOnly Today() => DateOnly.FromDateTime(DateTime.UtcNow);
}

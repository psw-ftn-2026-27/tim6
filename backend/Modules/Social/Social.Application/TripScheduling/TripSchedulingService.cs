using Shared.Domain.Exceptions;
using Social.Application.ActivityProposals;
using Social.Application.Trips;
using Social.Application.TripSchedules;
using Social.Domain.ActivityProposals;
using Social.Domain.Trips;
using Social.Domain.TripSchedules;

namespace Social.Application.TripScheduling;

public sealed class TripSchedulingService
{
    private readonly ITripRepository _tripRepository;
    private readonly IActivityProposalRepository _proposalRepository;
    private readonly ITripScheduleRepository _scheduleRepository;
    private readonly ActivityPlanner _activityPlanner;
    private readonly IUnitOfWork _unitOfWork;

    public TripSchedulingService(
        ITripRepository tripRepository,
        IActivityProposalRepository proposalRepository,
        ITripScheduleRepository scheduleRepository,
        ActivityPlanner activityPlanner,
        IUnitOfWork unitOfWork)
    {
        _tripRepository = tripRepository;
        _proposalRepository = proposalRepository;
        _scheduleRepository = scheduleRepository;
        _activityPlanner = activityPlanner;
        _unitOfWork = unitOfWork;
    }

    public async Task ScheduleActivityAsync(Guid tripId, Guid userId, ScheduleActivityDto dto)
    {
        var trip = await GetTripAsync(tripId);
        var proposal = await GetProposalAsync(tripId, dto.ProposalId);
        var schedule = await _scheduleRepository.GetByTripAsync(tripId);
        if (schedule is null)
        {
            schedule = new TripSchedule(tripId);
            _scheduleRepository.Add(schedule);
        }

        var start = new ActivityStart(dto.Date, dto.StartTime);
        _activityPlanner.Schedule(trip, schedule, proposal, userId, start, Today());
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task MoveActivityAsync(Guid tripId, Guid proposalId, Guid userId, MoveActivityDto dto)
    {
        var trip = await GetTripAsync(tripId);
        var schedule = await GetScheduleAsync(tripId);

        var start = new ActivityStart(dto.Date, dto.StartTime);
        _activityPlanner.Move(trip, schedule, proposalId, userId, start, Today());
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task RemoveActivityAsync(Guid tripId, Guid proposalId, Guid userId)
    {
        var trip = await GetTripAsync(tripId);
        var schedule = await GetScheduleAsync(tripId);

        _activityPlanner.Remove(trip, schedule, proposalId, userId, Today());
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

    private async Task<ActivityProposal> GetProposalAsync(Guid tripId, Guid proposalId)
    {
        var proposal = await _proposalRepository.GetByIdAsync(tripId, proposalId);
        if (proposal is null)
        {
            throw new NotFoundException($"Proposal {proposalId} does not exist in trip {tripId}.");
        }
        return proposal;
    }

    private async Task<TripSchedule> GetScheduleAsync(Guid tripId)
    {
        var schedule = await _scheduleRepository.GetByTripAsync(tripId);
        if (schedule is null)
        {
            throw new NotFoundException($"Trip {tripId} has no scheduled activities.");
        }
        return schedule;
    }

    private static DateOnly Today() => DateOnly.FromDateTime(DateTime.UtcNow);
}

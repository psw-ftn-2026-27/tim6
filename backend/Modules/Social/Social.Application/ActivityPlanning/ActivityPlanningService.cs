using Exploration.Contracts;
using Shared.Domain.Exceptions;
using Social.Application.ActivityProposals;
using Social.Application.Trips;
using Social.Domain.ActivityProposals;
using Social.Domain.Trips;

namespace Social.Application.ActivityPlanning;

public sealed class ActivityPlanningService
{
    private readonly ITripRepository _tripRepository;
    private readonly IActivityProposalRepository _proposalRepository;
    private readonly ActivityPlanner _activityPlanner;
    private readonly IExplorationApi _explorationApi;
    private readonly IUnitOfWork _unitOfWork;

    public ActivityPlanningService(
        ITripRepository tripRepository,
        IActivityProposalRepository proposalRepository,
        ActivityPlanner activityPlanner,
        IExplorationApi explorationApi,
        IUnitOfWork unitOfWork)
    {
        _tripRepository = tripRepository;
        _proposalRepository = proposalRepository;
        _activityPlanner = activityPlanner;
        _explorationApi = explorationApi;
        _unitOfWork = unitOfWork;
    }

    public async Task<Guid> ProposeTourAsync(Guid tripId, Guid userId, ProposeTourDto dto)
    {
        var trip = await GetTripAsync(tripId);
        // Checked before the tour, so the answer tells a user who is not a member nothing about the destination.
        trip.EnsureCanPlan(userId, Today());
        await EnsureTourAvailableAsync(trip.Destination, dto.TourId);
        var existingProposal = await _proposalRepository.GetByTourAsync(tripId, dto.TourId);

        var proposal = _activityPlanner.ProposeTour(trip, userId, dto.TourId, existingProposal, Today());
        _proposalRepository.Add(proposal);
        await _unitOfWork.SaveChangesAsync();

        return proposal.Id;
    }

    public async Task<Guid> ProposeLocationAsync(Guid tripId, Guid userId, ProposeLocationDto dto)
    {
        var trip = await GetTripAsync(tripId);
        var location = new ProposedLocation(dto.Name, dto.Latitude, dto.Longitude);

        var proposal = _activityPlanner.ProposeLocation(trip, userId, location, Today());
        _proposalRepository.Add(proposal);
        await _unitOfWork.SaveChangesAsync();

        return proposal.Id;
    }

    public async Task VoteAsync(Guid tripId, Guid proposalId, Guid userId)
    {
        var trip = await GetTripAsync(tripId);
        var proposal = await GetProposalAsync(tripId, proposalId);

        _activityPlanner.Vote(trip, proposal, userId, Today());
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task WithdrawVoteAsync(Guid tripId, Guid proposalId, Guid userId)
    {
        var trip = await GetTripAsync(tripId);
        var proposal = await GetProposalAsync(tripId, proposalId);

        _activityPlanner.WithdrawVote(trip, proposal, userId, Today());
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

    private async Task EnsureTourAvailableAsync(Destination destination, Guid tourId)
    {
        var searchArea = new TourSearchArea(destination.Latitude, destination.Longitude);
        var availableTours = await _explorationApi.GetPublishedToursNearAsync(
            searchArea.Latitude, searchArea.Longitude, TourSearchArea.RadiusInKilometers);
        if (availableTours.All(tour => tour.TourId != tourId))
        {
            throw new NotFoundException($"Tour {tourId} is not available at the destination of the trip.");
        }
    }

    private static DateOnly Today() => DateOnly.FromDateTime(DateTime.UtcNow);
}

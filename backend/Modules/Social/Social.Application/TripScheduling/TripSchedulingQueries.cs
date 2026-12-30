using Exploration.Contracts;
using Shared.Domain.Exceptions;
using Social.Application.ActivityPlanning;
using Social.Application.ActivityProposals;
using Social.Application.Trips;
using Social.Application.TripSchedules;

namespace Social.Application.TripScheduling;

public sealed class TripSchedulingQueries
{
    private readonly ITripReadRepository _tripReadRepository;
    private readonly ITripScheduleReadRepository _scheduleReadRepository;
    private readonly IActivityProposalReadRepository _proposalReadRepository;
    private readonly IExplorationApi _explorationApi;

    public TripSchedulingQueries(
        ITripReadRepository tripReadRepository,
        ITripScheduleReadRepository scheduleReadRepository,
        IActivityProposalReadRepository proposalReadRepository,
        IExplorationApi explorationApi)
    {
        _tripReadRepository = tripReadRepository;
        _scheduleReadRepository = scheduleReadRepository;
        _proposalReadRepository = proposalReadRepository;
        _explorationApi = explorationApi;
    }

    public async Task<TripScheduleDto> GetScheduleAsync(Guid tripId, Guid userId)
    {
        // A user who is not a member gets the same answer as for a trip that does not exist,
        // so another group's trip is not revealed.
        var trip = await _tripReadRepository.GetByIdForMemberAsync(tripId, userId);
        if (trip is null)
        {
            throw new NotFoundException($"Trip {tripId} does not exist.");
        }

        var activities = await _scheduleReadRepository.GetActivitiesAsync(tripId);
        var memberIds = trip.Members.Select(member => member.UserId).ToList();
        var proposals = await _proposalReadRepository.GetByTripAsync(tripId, memberIds, userId);
        var tours = await _explorationApi.GetToursByIdsAsync(
            proposals.Where(proposal => proposal.Tour is not null).Select(proposal => proposal.Tour!.TourId));

        var proposalsById = proposals.ToDictionary(proposal => proposal.Id);
        var scheduledIds = activities.Select(activity => activity.ProposalId).ToHashSet();

        return new TripScheduleDto(
            trip.StartDate,
            trip.EndDate,
            trip.Destination,
            activities
                .Select(activity => AddPlace(activity, proposalsById[activity.ProposalId], tours))
                .ToList(),
            proposals
                .Where(proposal => !scheduledIds.Contains(proposal.Id))
                .Select(proposal => ToUnscheduledProposal(proposal, tours))
                .ToList());
    }

    private static ScheduledActivityDto AddPlace(
        ScheduledActivityDto activity,
        ActivityProposalDto proposal,
        Dictionary<Guid, TourSummary> tours)
    {
        var tour = FindTour(proposal, tours);

        return activity with
        {
            Name = proposal.Location?.Name ?? tour?.Name,
            Latitude = proposal.Location?.Latitude ?? tour?.Latitude,
            Longitude = proposal.Location?.Longitude ?? tour?.Longitude
        };
    }

    private static UnscheduledProposalDto ToUnscheduledProposal(
        ActivityProposalDto proposal,
        Dictionary<Guid, TourSummary> tours)
    {
        var tour = FindTour(proposal, tours);

        return new UnscheduledProposalDto(
            proposal.Id,
            proposal.Location?.Name ?? tour?.Name,
            proposal.Location?.Latitude ?? tour?.Latitude,
            proposal.Location?.Longitude ?? tour?.Longitude,
            proposal.VoteCount);
    }

    private static TourSummary? FindTour(ActivityProposalDto proposal, Dictionary<Guid, TourSummary> tours)
    {
        return proposal.Tour is null ? null : tours.GetValueOrDefault(proposal.Tour.TourId);
    }
}

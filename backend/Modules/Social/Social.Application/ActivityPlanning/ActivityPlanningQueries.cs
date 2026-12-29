using Exploration.Contracts;
using Identity.Contracts;
using Shared.Domain.Exceptions;
using Social.Application.ActivityProposals;
using Social.Application.TripReading;
using Social.Application.Trips;
using Social.Domain.ActivityProposals;

namespace Social.Application.ActivityPlanning;

public sealed class ActivityPlanningQueries
{
    private readonly ITripReadRepository _tripReadRepository;
    private readonly IActivityProposalReadRepository _proposalReadRepository;
    private readonly IExplorationApi _explorationApi;
    private readonly IIdentityApi _identityApi;

    public ActivityPlanningQueries(
        ITripReadRepository tripReadRepository,
        IActivityProposalReadRepository proposalReadRepository,
        IExplorationApi explorationApi,
        IIdentityApi identityApi)
    {
        _tripReadRepository = tripReadRepository;
        _proposalReadRepository = proposalReadRepository;
        _explorationApi = explorationApi;
        _identityApi = identityApi;
    }

    public async Task<List<AvailableTourDto>> GetAvailableToursAsync(Guid tripId, Guid userId)
    {
        var trip = await GetTripForMemberAsync(tripId, userId);

        var searchArea = new TourSearchArea(trip.Destination.Latitude, trip.Destination.Longitude);
        var tours = await _explorationApi.GetPublishedToursNearAsync(
            searchArea.Latitude, searchArea.Longitude, TourSearchArea.RadiusInKilometers);
        var proposedTourIds = await _proposalReadRepository.GetProposedTourIdsAsync(tripId);

        return tours
            .Select(tour => new AvailableTourDto(
                tour.TourId,
                tour.Name,
                tour.Difficulty,
                tour.LengthInKilometers,
                tour.KeyPoints
                    .Select(keyPoint => new AvailableTourKeyPointDto(keyPoint.Name, keyPoint.Latitude, keyPoint.Longitude))
                    .ToList(),
                proposedTourIds.Contains(tour.TourId)))
            .ToList();
    }

    public async Task<List<ActivityProposalDto>> GetProposalsAsync(Guid tripId, Guid userId)
    {
        var trip = await GetTripForMemberAsync(tripId, userId);

        var memberIds = trip.Members.Select(member => member.UserId).ToList();
        var proposals = await _proposalReadRepository.GetByTripAsync(tripId, memberIds, userId);
        var tours = await _explorationApi.GetToursByIdsAsync(
            proposals.Where(proposal => proposal.Tour is not null).Select(proposal => proposal.Tour!.TourId));
        var proposers = await _identityApi.GetUsersByIdsAsync(proposals.Select(proposal => proposal.ProposerId).Distinct());

        return proposals
            .Select(proposal => proposal with
            {
                ProposerEmail = proposers.GetValueOrDefault(proposal.ProposerId)?.Email,
                Tour = proposal.Tour is null ? null : AddBasics(proposal.Tour, tours)
            })
            .ToList();
    }

    // A user who is not a member gets the same answer as for a trip that does not exist,
    // so another group's trip is not revealed.
    private async Task<TripDto> GetTripForMemberAsync(Guid tripId, Guid userId)
    {
        var trip = await _tripReadRepository.GetByIdForMemberAsync(tripId, userId);
        if (trip is null)
        {
            throw new NotFoundException($"Trip {tripId} does not exist.");
        }
        return trip;
    }

    private static ProposedTourDto AddBasics(ProposedTourDto proposedTour, Dictionary<Guid, TourSummary> tours)
    {
        var tour = tours.GetValueOrDefault(proposedTour.TourId);

        return proposedTour with
        {
            Name = tour?.Name,
            Difficulty = tour?.Difficulty,
            LengthInKilometers = tour?.LengthInKilometers
        };
    }
}

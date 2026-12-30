using Exploration.Contracts;
using Social.Domain.Audiences;

namespace Social.Application.Audiences;

// The one place the data a tourist's offers are derived from is loaded. Showing the offers and
// answering one need the same step, so it lives here instead of being repeated in each class.
public sealed class AudienceHistoryLoader
{
    private readonly IAudienceMembershipRepository _membershipRepository;
    private readonly IDeclinedAudienceOfferRepository _declinedOfferRepository;
    private readonly IExplorationApi _explorationApi;

    public AudienceHistoryLoader(
        IAudienceMembershipRepository membershipRepository,
        IDeclinedAudienceOfferRepository declinedOfferRepository,
        IExplorationApi explorationApi)
    {
        _membershipRepository = membershipRepository;
        _declinedOfferRepository = declinedOfferRepository;
        _explorationApi = explorationApi;
    }

    public async Task<AudienceHistory> LoadAsync(Guid touristId)
    {
        var completedToursByUser = await _explorationApi.GetCompletedToursByUsersAsync([touristId]);
        var completedTours = completedToursByUser.GetValueOrDefault(touristId, [])
            .Select(tour => new CompletedTour(touristId, tour.TourId, tour.Name, tour.AuthorId, tour.CompletedAt))
            .ToList();
        var memberships = await _membershipRepository.GetByTouristAsync(touristId);
        var declinedOffers = await _declinedOfferRepository.GetByTouristAsync(touristId);

        return new AudienceHistory(touristId, completedTours, memberships, declinedOffers);
    }
}

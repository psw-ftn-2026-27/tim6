using Exploration.Contracts;
using Identity.Contracts;
using Social.Application.Audiences;
using Social.Domain.Audiences;

namespace Social.Application.AudienceMembership;

public sealed class AudienceMembershipQueries
{
    private readonly IAudienceMembershipReadRepository _membershipReadRepository;
    private readonly AudienceHistoryLoader _historyLoader;
    private readonly AudienceOfferProcessor _offerProcessor;
    private readonly IExplorationApi _explorationApi;
    private readonly IIdentityApi _identityApi;

    public AudienceMembershipQueries(
        IAudienceMembershipReadRepository membershipReadRepository,
        AudienceHistoryLoader historyLoader,
        AudienceOfferProcessor offerProcessor,
        IExplorationApi explorationApi,
        IIdentityApi identityApi)
    {
        _membershipReadRepository = membershipReadRepository;
        _historyLoader = historyLoader;
        _offerProcessor = offerProcessor;
        _explorationApi = explorationApi;
        _identityApi = identityApi;
    }

    public async Task<List<AudienceOfferDto>> GetMyOffersAsync(Guid touristId)
    {
        var history = await _historyLoader.LoadAsync(touristId);

        var offers = _offerProcessor.OpenOffers(history);

        var authors = await _identityApi.GetUsersByIdsAsync(offers.Select(offer => offer.AuthorId));
        var tourNames = history.CompletedTours.ToDictionary(tour => tour.TourId, tour => tour.TourName);
        return offers
            .OrderByDescending(offer => offer.TourCompletedAt)
            .Select(offer => new AudienceOfferDto(
                offer.AuthorId,
                authors.GetValueOrDefault(offer.AuthorId)?.Email,
                offer.TourId,
                tourNames[offer.TourId],
                offer.TourCompletedAt))
            .ToList();
    }

    public async Task<List<MyAudienceDto>> GetMyAudiencesAsync(Guid touristId)
    {
        var audiences = await _membershipReadRepository.GetActiveByTouristAsync(touristId);
        var authors = await _identityApi.GetUsersByIdsAsync(audiences.Select(audience => audience.AuthorId));
        var tours = await _explorationApi.GetTourCardsAsync(audiences.Select(audience => audience.OriginTourId));
        return audiences.Select(audience => audience with
        {
            AuthorEmail = authors.GetValueOrDefault(audience.AuthorId)?.Email,
            OriginTourName = tours.GetValueOrDefault(audience.OriginTourId)?.Name
        }).ToList();
    }
}

using Exploration.Contracts;
using Shared.Domain.Exceptions;
using Social.Application.Audiences;
using Social.Domain.Audiences;

namespace Social.Application.AudienceMembership;

public sealed class AudienceMembershipService
{
    private readonly IAudienceMembershipRepository _membershipRepository;
    private readonly IDeclinedAudienceOfferRepository _declinedOfferRepository;
    private readonly AudienceOfferProcessor _offerProcessor;
    private readonly IExplorationApi _explorationApi;
    private readonly IUnitOfWork _unitOfWork;

    public AudienceMembershipService(
        IAudienceMembershipRepository membershipRepository,
        IDeclinedAudienceOfferRepository declinedOfferRepository,
        AudienceOfferProcessor offerProcessor,
        IExplorationApi explorationApi,
        IUnitOfWork unitOfWork)
    {
        _membershipRepository = membershipRepository;
        _declinedOfferRepository = declinedOfferRepository;
        _offerProcessor = offerProcessor;
        _explorationApi = explorationApi;
        _unitOfWork = unitOfWork;
    }

    public async Task JoinAsync(Guid touristId, Guid authorId)
    {
        var completedTours = await GetCompletedToursAsync(touristId);
        var memberships = await _membershipRepository.GetByTouristAsync(touristId);
        var declinedOffers = await _declinedOfferRepository.GetByTouristAsync(touristId);

        var membership = _offerProcessor.Join(touristId, authorId, completedTours, memberships, declinedOffers);
        _membershipRepository.Add(membership);
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task DeclineAsync(Guid touristId, Guid authorId)
    {
        var completedTours = await GetCompletedToursAsync(touristId);
        var memberships = await _membershipRepository.GetByTouristAsync(touristId);
        var declinedOffers = await _declinedOfferRepository.GetByTouristAsync(touristId);

        var declinedOffer = _offerProcessor.Decline(touristId, authorId, completedTours, memberships, declinedOffers);
        _declinedOfferRepository.Add(declinedOffer);
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task LeaveAsync(Guid touristId, Guid authorId)
    {
        var membership = await _membershipRepository.GetActiveAsync(touristId, authorId)
            ?? throw new NotFoundException("You are not a member of this audience.");

        membership.Leave();
        await _unitOfWork.SaveChangesAsync();
    }

    private async Task<List<CompletedTour>> GetCompletedToursAsync(Guid touristId)
    {
        var completedToursByUser = await _explorationApi.GetCompletedToursByUsersAsync([touristId]);
        return completedToursByUser.GetValueOrDefault(touristId, [])
            .Select(tour => new CompletedTour(touristId, tour.TourId, tour.Name, tour.AuthorId, tour.CompletedAt))
            .ToList();
    }
}

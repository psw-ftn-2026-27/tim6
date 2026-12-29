using Shared.Domain.Exceptions;
using Social.Application.Audiences;
using Social.Domain.Audiences;

namespace Social.Application.AudienceMembership;

public sealed class AudienceMembershipService
{
    private readonly IAudienceMembershipRepository _membershipRepository;
    private readonly IDeclinedAudienceOfferRepository _declinedOfferRepository;
    private readonly AudienceHistoryLoader _historyLoader;
    private readonly AudienceOfferProcessor _offerProcessor;
    private readonly IUnitOfWork _unitOfWork;

    public AudienceMembershipService(
        IAudienceMembershipRepository membershipRepository,
        IDeclinedAudienceOfferRepository declinedOfferRepository,
        AudienceHistoryLoader historyLoader,
        AudienceOfferProcessor offerProcessor,
        IUnitOfWork unitOfWork)
    {
        _membershipRepository = membershipRepository;
        _declinedOfferRepository = declinedOfferRepository;
        _historyLoader = historyLoader;
        _offerProcessor = offerProcessor;
        _unitOfWork = unitOfWork;
    }

    public async Task JoinAsync(Guid touristId, Guid authorId)
    {
        var history = await _historyLoader.LoadAsync(touristId);

        var membership = _offerProcessor.Join(history, authorId);
        _membershipRepository.Add(membership);
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task DeclineAsync(Guid touristId, Guid authorId)
    {
        var history = await _historyLoader.LoadAsync(touristId);

        var declinedOffer = _offerProcessor.Decline(history, authorId);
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
}

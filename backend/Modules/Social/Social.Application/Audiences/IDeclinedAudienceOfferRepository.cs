using Social.Domain.Audiences;

namespace Social.Application.Audiences;

public interface IDeclinedAudienceOfferRepository
{
    Task<List<DeclinedAudienceOffer>> GetByTouristAsync(Guid touristId);
    void Add(DeclinedAudienceOffer declinedOffer);
}

using Microsoft.EntityFrameworkCore;
using Social.Application.Audiences;
using Social.Domain.Audiences;

namespace Social.Infrastructure.Persistence.Audiences;

internal sealed class DeclinedAudienceOfferRepository : IDeclinedAudienceOfferRepository
{
    private readonly SocialDbContext _dbContext;

    public DeclinedAudienceOfferRepository(SocialDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<List<DeclinedAudienceOffer>> GetByTouristAsync(Guid touristId)
    {
        return _dbContext.DeclinedAudienceOffers
            .Where(declined => declined.TouristId == touristId)
            .ToListAsync();
    }

    public void Add(DeclinedAudienceOffer declinedOffer)
    {
        _dbContext.DeclinedAudienceOffers.Add(declinedOffer);
    }
}

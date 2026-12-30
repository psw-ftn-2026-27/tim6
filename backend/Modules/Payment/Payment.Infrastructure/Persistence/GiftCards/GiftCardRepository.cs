using Microsoft.EntityFrameworkCore;
using Payment.Application.GiftCards;
using Payment.Domain.GiftCards;

namespace Payment.Infrastructure.Persistence.GiftCards;

internal sealed class GiftCardRepository : IGiftCardRepository
{
    private readonly PaymentDbContext _dbContext;

    public GiftCardRepository(PaymentDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<GiftCard?> GetByIdAsync(Guid id)
    {
        return _dbContext.GiftCards.FirstOrDefaultAsync(giftCard => giftCard.Id == id);
    }

    public Task<List<GiftCard>> GetByIdsAsync(IReadOnlyCollection<Guid> ids)
    {
        var idList = ids.ToList();
        return _dbContext.GiftCards.Where(giftCard => idList.Contains(giftCard.Id)).ToListAsync();
    }

    public void Add(GiftCard giftCard)
    {
        _dbContext.GiftCards.Add(giftCard);
    }
}

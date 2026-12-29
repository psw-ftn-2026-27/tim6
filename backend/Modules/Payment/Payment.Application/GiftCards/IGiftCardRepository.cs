using Payment.Domain.GiftCards;

namespace Payment.Application.GiftCards;

public interface IGiftCardRepository
{
    Task<GiftCard?> GetByIdAsync(Guid id);
    Task<List<GiftCard>> GetByIdsAsync(IReadOnlyCollection<Guid> ids);
    void Add(GiftCard giftCard);
}

using Games.Domain.CoinAccounts;

namespace Games.Application.CoinAccounts;

public interface ICoinAccountRepository
{
    Task<CoinAccount?> GetByTouristAsync(Guid touristId);
    void Add(CoinAccount account);
}

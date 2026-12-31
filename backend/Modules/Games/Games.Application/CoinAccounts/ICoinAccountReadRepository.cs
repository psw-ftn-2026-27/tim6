using Games.Application.Coins;
using Shared.Domain;

namespace Games.Application.CoinAccounts;

public interface ICoinAccountReadRepository
{
    // One page of the tourist's coin changes, the newest first and the starting balance last. Null for
    // a tourist without an account.
    Task<PageResult<CoinChangeDto>?> GetHistoryAsync(Guid touristId, int page, int pageSize);
}

using Games.Domain.CoinAccounts;

namespace Games.Application.Coins;

// Amount is negative for spent coins. ReasonName is null for a plan and for the starting balance, and
// OccurredAt is null only for the starting balance.
public sealed record CoinChangeDto(
    int Amount,
    CoinReasonKind ReasonKind,
    string? ReasonName,
    DateTime? OccurredAt);

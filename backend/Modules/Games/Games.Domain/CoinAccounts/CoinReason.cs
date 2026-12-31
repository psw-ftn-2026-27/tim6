namespace Games.Domain.CoinAccounts;

// Why the coins changed. The name is the one the challenge or the spot had at that moment, so the
// history stays the same after it is renamed or deleted. A plan and the starting balance have no name.
public sealed record CoinReason(CoinReasonKind Kind, string? Name);

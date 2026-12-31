namespace Games.Domain.CoinAccounts;

// Why the coins changed. The name is the one the challenge or the spot had at that moment, so the
// history stays the same after it is renamed or deleted; for an unlocked episode it is the name of the
// story and of the episode. A plan and the starting balance have no name.
public sealed record CoinReason(CoinReasonKind Kind, string? Name);

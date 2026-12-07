using Payment.Domain.Wallets;

namespace Payment.Application.Wallets;

public sealed record TransactionDto(
    Guid Id,
    TransactionType Type,
    int Amount,
    DateTime CreatedAt,
    bool IsCancelled,
    DateTime? CancelledAt,
    string? CancellationReason);

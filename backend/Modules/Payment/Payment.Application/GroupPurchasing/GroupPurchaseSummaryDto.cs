using Payment.Domain.GroupPurchases;

namespace Payment.Application.GroupPurchasing;

public sealed record GroupPurchaseSummaryDto(
    Guid Id,
    string ProductName,
    DateTime Deadline,
    GroupPurchaseStatus Status,
    bool IsOrganizer);

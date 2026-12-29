using Payment.Domain.GroupPurchases;

namespace Payment.Application.GroupPurchasing;

public sealed record GroupPurchaseDetailsDto(
    Guid Id,
    string ProductName,
    int GroupPrice,
    int CoveredAmount,
    DateTime Deadline,
    GroupPurchaseStatus Status,
    bool IsOrganizer,
    Guid? MyGiftCardId,
    List<GroupPurchaseParticipantDto> Participants);

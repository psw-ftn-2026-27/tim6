namespace Payment.Application.GroupPurchasing;

public sealed record GroupPurchaseParticipantDto(
    Guid UserId,
    string? Email,
    int? ShareAmount,
    bool LacksCoverage,
    bool AlreadyOwnsTour);

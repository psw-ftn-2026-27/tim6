namespace Payment.Application.GroupPurchasing;

public sealed record OpenGroupPurchaseDto(Guid ProductId, DateTime Deadline, int Amount, Guid? GiftCardId);

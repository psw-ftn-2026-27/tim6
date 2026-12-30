namespace Payment.Application.DiscountAuthoring;

public sealed record SaveTieredDiscountDto(List<Guid> ProductIds, DiscountTiersDto Tiers, DateOnly Start, DateOnly End);

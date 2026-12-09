namespace Payment.Application.DiscountAuthoring;

public sealed record SaveDiscountDto(List<Guid> ProductIds, int Percentage, DateOnly Start, DateOnly End);

namespace Payment.Application.GroupPriceAuthoring;

public sealed record ProductGroupPricesDto(Guid ProductId, string ProductName, List<GroupPriceTierDto> Tiers);

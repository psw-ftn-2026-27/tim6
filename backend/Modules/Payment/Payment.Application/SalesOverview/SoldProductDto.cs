namespace Payment.Application.SalesOverview;

public sealed record SoldProductDto(Guid EntityId, string Name, int SaleCount, int Earnings);

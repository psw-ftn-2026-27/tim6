namespace Payment.Application.SalesOverview;

public sealed record ProductSalesDto(Guid EntityId, string Name, int SaleCount, int Earnings);

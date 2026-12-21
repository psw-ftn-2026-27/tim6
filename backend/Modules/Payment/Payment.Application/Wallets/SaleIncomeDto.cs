namespace Payment.Application.Wallets;

public sealed record SaleIncomeDto(Guid Id, int Amount, DateTime ReceivedAt, List<string> ProductNames);

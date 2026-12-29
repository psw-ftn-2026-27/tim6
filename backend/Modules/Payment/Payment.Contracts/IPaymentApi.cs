namespace Payment.Contracts;

public interface IPaymentApi
{
    Task PutProductInOfferAsync(Guid entityId, string name, Guid ownerId, int price);
    Task WithdrawProductFromOfferAsync(Guid entityId);
    Task ReturnProductToOfferAsync(Guid entityId);
    Task<int> GetProductPriceAsync(Guid entityId);

    /// <summary>
    /// The price after a discount active today, or the regular price when there is none; coupons are not included.
    /// An entity without a product is left out of the result. A product withdrawn from the offer is still included.
    /// </summary>
    Task<Dictionary<Guid, int>> GetCurrentProductPricesAsync(IEnumerable<Guid> entityIds);

    Task<bool> HasPurchasedAsync(Guid userId, Guid entityId);
}

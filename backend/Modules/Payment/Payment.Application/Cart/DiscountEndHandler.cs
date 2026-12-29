using Payment.Application.Discounts;
using Shared.Contracts.Jobs;

namespace Payment.Application.Cart;

public sealed class DiscountEndHandler : IJobHandler
{
    private readonly CartService _cartService;

    public DiscountEndHandler(CartService cartService)
    {
        _cartService = cartService;
    }

    public string JobName => DiscountJobs.End;

    public Task HandleAsync(Guid? entityId, DateTime scheduledFor)
    {
        return _cartService.EndDiscountInCartsAsync(entityId!.Value);
    }
}

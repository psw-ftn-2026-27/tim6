using Payment.Application.Discounts;
using Shared.Contracts.Jobs;

namespace Payment.Application.Cart;

public sealed class DiscountStartHandler : IJobHandler
{
    private readonly CartService _cartService;

    public DiscountStartHandler(CartService cartService)
    {
        _cartService = cartService;
    }

    public string JobName => DiscountJobs.Start;

    public Task HandleAsync(Guid? entityId, DateTime scheduledFor)
    {
        return _cartService.StartDiscountInCartsAsync(entityId!.Value);
    }
}

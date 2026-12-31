using Payment.Domain.Discounts;
using Payment.Domain.Products;
using Shared.Domain.Exceptions;

namespace Payment.Domain.Carts;

public sealed class CartFiller
{
    public void AddProduct(
        Cart cart,
        Product product,
        IReadOnlyCollection<Discount> productDiscounts,
        DateOnly today,
        bool isAlreadyPurchased)
    {
        if (!product.IsInOffer)
        {
            throw new DomainException("A product that is not in the offer cannot be added to the cart.");
        }

        if (isAlreadyPurchased)
        {
            throw new DomainException("A product that is already purchased cannot be added to the cart.");
        }

        var activeDiscount = productDiscounts
            .FirstOrDefault(discount => discount.StatusOn(today) == DiscountStatus.Active);
        var price = activeDiscount?.PriceFor(product.Id, product.Price) ?? product.Price;

        cart.AddItem(product.EntityId, product.Name, price);
    }
}

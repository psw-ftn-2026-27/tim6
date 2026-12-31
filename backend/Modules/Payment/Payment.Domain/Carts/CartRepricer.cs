using Payment.Domain.Discounts;
using Payment.Domain.Products;

namespace Payment.Domain.Carts;

public sealed class CartRepricer
{
    public void StartDiscount(
        Discount discount,
        IReadOnlyCollection<Product> products,
        IReadOnlyCollection<Cart> carts)
    {
        var discountedProducts = products.Where(product => discount.ProductIds.Contains(product.Id));

        foreach (var product in discountedProducts)
        {
            ChangePriceInCarts(product.EntityId, discount.PriceFor(product.Id, product.Price), carts);
        }
    }

    public void EndDiscount(IReadOnlyCollection<Product> products, IReadOnlyCollection<Cart> carts)
    {
        foreach (var product in products)
        {
            ChangePriceInCarts(product.EntityId, product.Price, carts);
        }
    }

    private static void ChangePriceInCarts(Guid entityId, int price, IReadOnlyCollection<Cart> carts)
    {
        var cartsWithProduct = carts.Where(cart => cart.Items.Any(item => item.EntityId == entityId));

        foreach (var cart in cartsWithProduct)
        {
            cart.ChangeItemPrice(entityId, price);
        }
    }
}

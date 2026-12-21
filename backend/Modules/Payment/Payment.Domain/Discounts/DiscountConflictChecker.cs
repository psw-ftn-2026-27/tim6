using Payment.Domain.Products;
using Shared.Domain.Exceptions;

namespace Payment.Domain.Discounts;

public sealed class DiscountConflictChecker
{
    public void EnsureProductsAreOwnedAndInOffer(Discount discount, IReadOnlyCollection<Product> ownerProducts)
    {
        var allowedProductIds = ownerProducts
            .Where(product => product.OwnerId == discount.OwnerId && product.IsInOffer)
            .Select(product => product.Id)
            .ToList();

        if (discount.ProductIds.Any(productId => !allowedProductIds.Contains(productId)))
        {
            throw new DomainException("A discount can include only your own products that are in the offer.");
        }
    }

    public void EnsureNoOverlap(Discount discount, IReadOnlyCollection<Discount> otherDiscounts)
    {
        var overlaps = otherDiscounts
            .Where(other => other.Id != discount.Id)
            .Any(other => other.ProductIds.Intersect(discount.ProductIds).Any()
                && other.Period.OverlapsWith(discount.Period));

        if (overlaps)
        {
            throw new DomainException("A product is already in another discount during this period.");
        }
    }
}

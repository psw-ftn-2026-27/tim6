using Payment.Domain.Products;
using Shared.Domain.Exceptions;

namespace Payment.Domain.GroupPurchases;

public sealed class GroupPurchaseOpener
{
    public GroupPurchase Open(
        Guid organizerId,
        Product product,
        DateTime deadline,
        Share organizersShare,
        bool isAlreadyPurchased,
        DateTime now)
    {
        if (!product.IsInOffer)
        {
            throw new DomainException("A group purchase cannot be opened for a tour that is not in the offer.");
        }

        if (isAlreadyPurchased)
        {
            throw new DomainException("A group purchase cannot be opened for a tour you already own.");
        }

        return new GroupPurchase(organizerId, product.Id, deadline, organizersShare, now);
    }
}
